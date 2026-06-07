# A* Pathfinding - Hamster Simulator

A complete A* pathfinding implementation in Unity, featuring **binary heap optimization**, **path smoothing**, **movement penalties**, and a **state machine-driven agent**. Hamsters navigate a grid-based world finding optimal paths to their targets.

![A* Pathfinding Demo](screenshots/astart.gif)
*Hamsters using A* pathfinding to navigate around obstacles with smoothed paths*

## 🎯 Project Goals

After using Unity's NavMesh in previous projects, I wanted to **understand pathfinding from scratch**. A* is the foundation of most game AI navigation, and implementing it teaches you about graph search, heuristics, and data structure optimization.

**Learning Objectives:**
- Implement A* algorithm from scratch
- Optimize with **binary heap** (priority queue)
- Build **path smoothing** for natural movement
- Create **state machine** for agent behavior
- Handle **async path requests** with callback queue

## 🔧 Core Systems

### 1. A* Algorithm

The classic pathfinding algorithm using **F = G + H** cost calculation:

```
G Cost = distance from start node
H Cost = heuristic distance to target (estimated)
F Cost = G + H (total estimated cost)
```

A* picks the node with the **lowest F cost** to explore next.

**Main Loop:**
```csharp
Heap<Point> open = new Heap<Point>(grid.MaxSize);
HashSet<Point> close = new HashSet<Point>();
open.Add(startPoint);

while (open.Count > 0) {
    Point current = open.RemoveAndGetFirstItem(); // Lowest F cost
    close.Add(current);
    
    if (current == target) break;  // Path found!
    
    foreach (var neighbor in grid.GetNeighbours(current)) {
        if (!neighbor.Walkable || close.Contains(neighbor)) continue;
        
        int newGCost = current.GCost + GetDistance(current, neighbor);
        if (newGCost < neighbor.GCost || !open.Contains(neighbor)) {
            neighbor.GCost = newGCost;
            neighbor.HCost = GetDistance(neighbor, target);
            neighbor.Parent = current;
            
            if (!open.Contains(neighbor))
                open.Add(neighbor);
            else
                open.UpdateItem(neighbor);
        }
    }
}
```

### 2. Binary Heap Optimization

Instead of scanning a list for the lowest F cost (O(n)), uses a **binary heap** for O(log n) retrieval.

**Why Binary Heap:**
```
List approach:
  - Find lowest F cost: O(n) - check every item
  - Add item: O(1)
  - Total per iteration: O(n)

Binary Heap approach:  
  - Find lowest F cost: O(1) - always at top
  - Add item: O(log n) - bubble up
  - Total per iteration: O(log n)
```

**Performance Impact:**
For a 100×100 grid (10,000 nodes), binary heap is **~100× faster** than linear search.

**Implementation:**
```csharp
public class Heap<T> where T : IHeapItem<T> {
    T[] items;
    
    public void Add(T item) {
        item.HeapIndex = currentItemCount;
        items[currentItemCount] = item;
        SortUp(item);  // Bubble up to correct position
    }
    
    public T RemoveAndGetFirstItem() {
        T firstItem = items[0];
        items[0] = items[lastIndex];
        SortDown(items[0]);  // Bubble down to correct position
        return firstItem;
    }
}
```

### 3. Distance Heuristic

Uses **diagonal distance** (better than Manhattan for 8-directional movement):

```csharp
int distX = Abs(a.X - b.X);
int distZ = Abs(a.Z - b.Z);

// 14 = diagonal cost (√2 × 10)
// 10 = straight cost
if (distX > distZ)
    return distZ * 14 + (distX - distZ) * 10;
else
    return distX * 14 + (distZ - distX) * 10;
```

This properly accounts for diagonal movement being longer than straight movement.

### 4. Path Smoothing

Raw A* paths zigzag along grid cells. Path smoothing creates natural movement:

```csharp
Vector3[] SimplifyPath(List<Point> path) {
    List<Vector3> waypoints = new List<Vector3>();
    Vector2 lastDirection = Vector2.zero;
    
    for (int i = 1; i < path.Count; i++) {
        Vector2 newDirection = path[i-1].Index - path[i].Index;
        
        // Only add waypoint when direction changes
        if (newDirection != lastDirection)
            waypoints.Add(path[i-1].Position);
        
        lastDirection = newDirection;
    }
    return waypoints.ToArray();
}
```

**Result:** Instead of 50 zigzag points, you get 4-5 corner points. Cleaner movement, fewer waypoints.

### 5. Movement Penalties

Different terrain has different traversal costs:

```csharp
int newGCost = current.GCost 
             + GetDistance(current, neighbor) 
             + neighbor.MovementPenalty;
```

This allows:
- Roads (low penalty) preferred over grass
- Mud/water (high penalty) avoided when possible
- Realistic AI behavior

### 6. Async Path Request System

Pathfinding can be expensive — done asynchronously to prevent frame drops:

```csharp
public static void RequestPath(Vector3 start, Vector3 target, 
                                Action<Vector3[], bool> callback) {
    PathRequest request = new PathRequest(start, target, callback);
    Instance.pathRequestQueue.Enqueue(request);
    Instance.TryProcessNext();
}
```

**Queue System:**
- Multiple agents can request paths simultaneously
- Processed one at a time to avoid spikes
- Callback returns path when ready

### 7. State Machine for Agents

Hamsters use a state machine for behavior:

```
HamsterIdleState → (target acquired) → HamsterMoveState
HamsterMoveState → (reached target) → HamsterIdleState
```

This separates pathfinding logic from agent behavior cleanly.

## 💡 What I Learned

### Algorithm Design
- A* is just **best-first search** with a smart heuristic
- Heuristic must be **admissible** (never overestimate)
- Diagonal distance > Manhattan for 8-direction movement
- Movement penalties create realistic terrain preferences

### Data Structure Optimization
- The **right data structure** is everything
- Binary heap turns O(n) into O(log n)
- Generic constraints (`where T : IHeapItem<T>`) for type-safe reusability
- HashSet for O(1) "contains" checks

### Performance Considerations
- Pathfinding can freeze the game if synchronous
- Queue-based request system smooths CPU load
- Path smoothing reduces movement waypoints significantly
- Cache neighbor lookups when possible

### Software Architecture
- Separation of concerns: PathManager (requests) vs NavigationController (algorithm) vs Grid (data)
- Static singleton for global access
- Callback-based async communication
- Generic Heap reusable across projects

## 📊 Performance Notes

For a 100×100 grid finding paths across the map:

| Component | Without Optimization | With Optimization |
|-----------|---------------------|-------------------|
| Open list scan | ~10,000 ops | Binary heap (log n) |
| Path length | ~50 waypoints | ~5 waypoints (smoothed) |
| Frame impact | Frame freeze | Async queue |

## 🛠️ Technical Stack

- **Unity 2021.3+**
- **Pure C#** A* implementation
- **Custom Binary Heap** (generic)
- **State Machine** for agents
- **Coroutine-based** async pathfinding

## 📂 Code Structure

```
Assets/
├── PathManager.cs              # Request queue & callbacks
├── NavigationController.cs     # A* algorithm
├── Grid.cs                     # Grid data structure
├── Point.cs                    # Grid node (with G, H, F costs)
├── Heap.cs                     # Generic binary heap
├── HamsterController.cs        # Agent control
├── StateMachine.cs             # Base state machine
├── HamsterState.cs             # Base state class
├── HamsterIdleState.cs         # Waiting behavior
└── HamsterMoveState.cs         # Following path
```

## 🔍 Challenges & Solutions

**Frame Drops on Large Paths**
- Problem: Long pathfinding froze the game
- Solution: Async request queue with one-per-frame processing

**Zigzag Movement**
- Problem: Raw A* paths had unnatural turns
- Solution: Path smoothing — only keep direction-change waypoints

**Performance with Many Agents**
- Problem: 50+ hamsters requesting paths caused lag
- Solution: Binary heap + queue system handles concurrent requests gracefully

**Diagonal Movement Costs**
- Problem: Treating diagonals as cost 1 caused unrealistic paths
- Solution: Diagonal = 14, straight = 10 (approximates √2)

## 📚 Learning Resource

This implementation was built following:
- **Sebastian Lague's A* Pathfinding Tutorial Series** — Excellent step-by-step breakdown with clear explanations

Sebastian's series is considered the gold standard for learning A* in Unity. The implementation here follows his core teachings with my own modifications and state machine integration.

## 🎯 Possible Improvements

- [ ] Hierarchical pathfinding for huge maps
- [ ] Dynamic obstacle avoidance
- [ ] Multi-threaded pathfinding (Jobs System)
- [ ] Path post-processing (Catmull-Rom smoothing)
- [ ] Theta* algorithm for any-angle paths
- [ ] Visualization tool for debugging

## ⚠️ Note

This is a **learning implementation** of A*. For production games, Unity's NavMesh is more feature-complete. But understanding A* gives you the foundation to build custom pathfinding when NavMesh doesn't fit your needs.

---

**Developer**: Mert Özzencir  
**GitHub**: [MertOzzencir](https://github.com/MertOzzencir)  
**Learning Focus**: Algorithm implementation, data structure optimization, game AI navigation  
**Credits**: Built following **Sebastian Lague's A* Pathfinding Tutorial Series** — an excellent resource for learning game algorithms