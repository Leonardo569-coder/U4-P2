using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U4_P2
{
    class Graph
    {
        private Dictionary<string, List<string>> adjacencyList;

        public Graph()
        {
            adjacencyList = new Dictionary<string, List<string>>();
        }

        // Add a city (vertex)
        public void AddCity(string city)
        {
            if (!adjacencyList.ContainsKey(city))
            {
                adjacencyList[city] = new List<string>();
            }
        }

        // Add a path (edge) - Undirected Graph
        public void AddPath(string city1, string city2)
        {
            AddCity(city1);
            AddCity(city2);

            adjacencyList[city1].Add(city2);
            adjacencyList[city2].Add(city1);
        }

        // Display graph
        public void DisplayGraph()
        {
            Console.WriteLine("\n--- Connection Map ---");
            foreach (var city in adjacencyList)
            {
                Console.Write($"{city.Key} connects to: ");
                foreach (var neighbor in city.Value)
                {
                    Console.Write($"{neighbor} ");
                }
                Console.WriteLine();
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Graph graph = new Graph();

            graph.AddPath("City A", "City B");
            graph.AddPath("City A", "City C");
            graph.AddPath("City B", "City D");

            graph.DisplayGraph();

            Console.ReadKey();
        }
    }
}