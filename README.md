# Liv'in Paris

A platform where home cooks in Paris sell meals and deliver them by metro.

Second-year project at ESILV (2025), made by a team of three. It combines three subjects: databases (MySQL), graph theory (the Paris metro network) and object-oriented programming (C#).

## Two applications

- **`LivInParis_SQL`**: console app connected to a MySQL database. Create an account, add recipes and dishes, order, rate cooks and clients, manage a balance, and deliver an order using the metro graph.
- **`Projet_PSI`**: Windows Forms app that draws the Paris metro and finds the shortest path between two stations with Dijkstra, Bellman-Ford or Floyd-Warshall. It also colours the graph so that two neighbouring stations never share a colour.

## Files

| Path | Role |
|---|---|
| `Projet_PSI/Models/` | Graph, nodes, links and algorithms |
| `TestProject1/` | Unit tests of the graph (MSTest) |
| `livinparis.sql` | Database structure and fictional sample data |
| `MetroParis.csv` | Metro stations: line, name, position |

## Run it

You need Windows, the .NET 8 SDK and MySQL 8.

```
mysql -u root -p -e "CREATE DATABASE livinparis9"
mysql -u root -p livinparis9 < livinparis.sql
```

Put your MySQL password in an environment variable (never in the code), then open `Projet_PSI.sln` in Visual Studio and restart it if it was already open:

```
setx LIVINPARIS_MDP "your_password"
```

Run the tests with `dotnet test`. Sample account: ID `14`, password `demo`.
