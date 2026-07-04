using System.Collections.Generic;

namespace Framework.Pathfinding
{
    /// <summary>
    /// Breadth-first search over an <see cref="IPathGraph{TNode}"/> for unweighted needs: a shortest
    /// path by step count, and reachable-set / movement-range queries (what the corpus computed by
    /// abusing repeated A* calls). Cheaper than A* when all steps cost the same.
    /// </summary>
    public static class BreadthFirst
    {
        /// <summary>Shortest path by number of steps, or null if unreachable.</summary>
        public static List<TNode> FindPath<TNode>(IPathGraph<TNode> graph, TNode start, TNode goal)
        {
            var comparer = EqualityComparer<TNode>.Default;
            var frontier = new Queue<TNode>();
            var cameFrom = new Dictionary<TNode, TNode>();
            var visited = new HashSet<TNode> { start };
            frontier.Enqueue(start);

            while (frontier.Count > 0)
            {
                TNode current = frontier.Dequeue();
                if (comparer.Equals(current, goal))
                    return PathReconstruction.Walk(cameFrom, current);

                foreach (TNode neighbour in graph.GetNeighbours(current))
                {
                    if (!graph.IsWalkable(neighbour) || !visited.Add(neighbour)) continue;
                    cameFrom[neighbour] = current;
                    frontier.Enqueue(neighbour);
                }
            }
            return null;
        }

        /// <summary>All nodes reachable from <paramref name="start"/> within <paramref name="maxSteps"/> (inclusive of start).</summary>
        public static HashSet<TNode> GetReachable<TNode>(IPathGraph<TNode> graph, TNode start, int maxSteps)
        {
            var reachable = new HashSet<TNode> { start };
            var frontier = new Queue<(TNode node, int steps)>();
            frontier.Enqueue((start, 0));

            while (frontier.Count > 0)
            {
                (TNode current, int steps) = frontier.Dequeue();
                if (steps >= maxSteps) continue;

                foreach (TNode neighbour in graph.GetNeighbours(current))
                {
                    if (!graph.IsWalkable(neighbour) || !reachable.Add(neighbour)) continue;
                    frontier.Enqueue((neighbour, steps + 1));
                }
            }
            return reachable;
        }
    }
}
