using System.Collections.Generic;
using Framework.Core;

namespace Framework.Pathfinding
{
    /// <summary>
    /// Generic A* over an <see cref="IPathGraph{TNode}"/>, reusing the Core
    /// <see cref="PriorityQueue{TElement,TPriority}"/> for the open set (vs the corpus' O(n) linear
    /// scan). Costs and cameFrom live in local dictionaries, so the search is reentrant and needs
    /// no per-query grid reset. Uses lazy deletion (stale queue entries are skipped via the closed set).
    /// </summary>
    public static class AStar
    {
        /// <summary>
        /// Find the least-cost path from <paramref name="start"/> to <paramref name="goal"/>, or null
        /// if unreachable. <paramref name="cost"/> is the total path cost (0 when no path).
        /// </summary>
        public static List<TNode> FindPath<TNode>(IPathGraph<TNode> graph, TNode start, TNode goal, out int cost)
        {
            var comparer = EqualityComparer<TNode>.Default;
            var open = new PriorityQueue<TNode, int>();
            var gCost = new Dictionary<TNode, int> { [start] = 0 };
            var cameFrom = new Dictionary<TNode, TNode>();
            var closed = new HashSet<TNode>();

            open.Enqueue(start, graph.Heuristic(start, goal));

            while (open.TryDequeue(out TNode current))
            {
                if (comparer.Equals(current, goal))
                {
                    cost = gCost[current];
                    return PathReconstruction.Walk(cameFrom, current);
                }
                if (!closed.Add(current)) continue; // stale duplicate — already expanded

                foreach (TNode neighbour in graph.GetNeighbours(current))
                {
                    if (closed.Contains(neighbour) || !graph.IsWalkable(neighbour)) continue;

                    int tentative = gCost[current] + graph.GetCost(current, neighbour);
                    if (!gCost.TryGetValue(neighbour, out int existing) || tentative < existing)
                    {
                        gCost[neighbour] = tentative;
                        cameFrom[neighbour] = current;
                        open.Enqueue(neighbour, tentative + graph.Heuristic(neighbour, goal));
                    }
                }
            }

            cost = 0;
            return null;
        }

        public static bool HasPath<TNode>(IPathGraph<TNode> graph, TNode start, TNode goal)
            => FindPath(graph, start, goal, out _) != null;
    }
}
