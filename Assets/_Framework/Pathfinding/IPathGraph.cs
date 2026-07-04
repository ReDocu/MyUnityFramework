using System.Collections.Generic;

namespace Framework.Pathfinding
{
    /// <summary>
    /// Abstraction the search algorithms operate over, so pathfinding is decoupled from any
    /// concrete map. Implement it for a grid (see <see cref="GridPathGraph"/>), a waypoint graph,
    /// a nav mesh, etc. <typeparamref name="TNode"/> must have value equality (structs like
    /// <c>GridPosition</c> are ideal).
    /// </summary>
    public interface IPathGraph<TNode>
    {
        IEnumerable<TNode> GetNeighbours(TNode node);

        /// <summary>Movement cost from <paramref name="a"/> to an adjacent <paramref name="b"/>.</summary>
        int GetCost(TNode a, TNode b);

        /// <summary>Admissible estimate from <paramref name="a"/> to <paramref name="b"/> (0 turns A* into Dijkstra).</summary>
        int Heuristic(TNode a, TNode b);

        bool IsWalkable(TNode node);
    }
}
