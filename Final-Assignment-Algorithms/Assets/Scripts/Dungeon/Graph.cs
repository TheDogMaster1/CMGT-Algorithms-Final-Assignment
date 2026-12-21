using System.Collections.Generic;

public class Graph<T>
{
    private Dictionary<T, List<T>> nodeList;

    public Graph()
    {
        nodeList = new();
    }

    public void ClearGraph()
    {   
        nodeList.Clear();
    }

    public void AddNode(T node)
    {
        if (!nodeList.ContainsKey(node))
        {
            nodeList[node] = new List<T>();
        }
    }

    public void RemoveNode(T node)
    {
        foreach (T child in ReturnAdjacents(node))
        {
            RemoveEdge(node, child);
        }
        nodeList.Remove(node);
    }

    public void AddEdge(T fromNode, T toNode)
    {
        if (!nodeList.ContainsKey(fromNode))
        {
            AddNode(fromNode);
        }
        if (!nodeList.ContainsKey(toNode))
        {
            AddNode(toNode);
        }

        nodeList[fromNode].Add(toNode);
        nodeList[toNode].Add(fromNode);
    }

    public bool BFSGraphSearch(HashSet<T> visited)
    {
        T firstNode = ReturnNodesList()[0];
        if (visited.Contains(firstNode))
        {
            firstNode = ReturnNodesList()[1];
        }
        Queue<T> queue = new();
        queue.Enqueue(firstNode);

        visited.Add(firstNode);
        while (queue.Count > 0)
        {
            T currentRoom = queue.Dequeue();
            foreach (T neighbor in ReturnAdjacents(currentRoom))
            {
                if (visited.Contains(neighbor)) continue;
                queue.Enqueue(neighbor);
                visited.Add(neighbor);
            }
        }
        bool everythingIsVisitable = ReturnGraphLength() == visited.Count;
        return everythingIsVisitable;
    }

    public List<T> ReturnGraphOrderedByBFS(List<T> roomList = null)
    {
        List<T> orderedList = new();
        HashSet<T> visited = new();
        T firstNode = ReturnNodesList()[0];
        Queue<T> queue = new();
        queue.Enqueue(firstNode);

        visited.Add(firstNode);
        while (queue.Count > 0)
        {
            T currentRoom = queue.Dequeue();
            if (roomList == null || roomList.Contains(currentRoom))
            {
                orderedList.Add(currentRoom);
            }
            foreach (T neighbor in ReturnAdjacents(currentRoom))
            {
                if (visited.Contains(neighbor)) continue;
                queue.Enqueue(neighbor);
                visited.Add(neighbor);
            }
        }
        return orderedList;
    }

    public void DFSGraphMaker(HashSet<T> visited, T currentNode, Graph<T> usedGraph)
    {
        visited.Add(currentNode);
        foreach (T neighbor in usedGraph.ReturnAdjacents(currentNode))
        {
            if (visited.Contains(neighbor)) continue;
            AddEdge(neighbor, currentNode);
            DFSGraphMaker(visited, neighbor, usedGraph);
        }
    }

    public void RemoveEdge(T fromNode, T toNode)
    {
        nodeList[fromNode].Remove(toNode);
        nodeList[toNode].Remove(fromNode);
    }

    public List<T> ReturnNodesList()
    {
        return new List<T>(nodeList.Keys);
    }

    public HashSet<T> ReturnNodesHashSet()
    {
        return new HashSet<T>(nodeList.Keys);
    }

    public List<T> ReturnAdjacents(T node)
    {
        return new List<T>(nodeList[node]);
    }

    public HashSet<T> ReturnAdjacentsHashSet(T node)
    {
        return new HashSet<T>(nodeList[node]);
    }

    public int ReturnGraphLength()
    {
        return nodeList.Count;
    }
}
