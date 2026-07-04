using System.Collections.Generic;

namespace Framework.Pathfinding
{
    /// <summary>
    /// Shared cameFrom-walk used by <see cref="AStar"/> and <see cref="BreadthFirst"/>:
    /// walk parents back from the goal, then reverse into start→goal order.
    /// </summary>
    internal static class PathReconstruction
    {
        internal static List<TNode> Walk<TNode>(Dictionary<TNode, TNode> cameFrom, TNode goal)
        {
            var path = new List<TNode> { goal };
            TNode current = goal;
            while (cameFrom.TryGetValue(current, out TNode previous))
            {
                current = previous;
                path.Add(current);
            }
            path.Reverse();
            return path;
        }
    }
}
