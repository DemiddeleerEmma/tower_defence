# Tower Defence

Un jeu de Tower Defense en C# avec Avalonia UI, réalisé pour le cours de Programmation orientée objet (ECAM, Ba3).

Le rapport du projet se trouve dans [RAPPORT.md](RAPPORT.md).

## Lancer le jeu

Il faut le [.NET 10 SDK](https://dotnet.microsoft.com/download). Ensuite, depuis le dossier du projet :

```bash
git clone https://github.com/DemiddeleerEmma/tower_defence.git
cd tower_defence
dotnet run
```

## Comment jouer

1. Choisis une difficulté sur l'écran d'accueil, puis lance la partie.
2. Clique sur une case constructible (les cases grises), puis achète une tour.
3. Clique sur une tour pour l'améliorer, la vendre ou changer sa stratégie de ciblage.
4. Pour gagner, repousse toutes les vagues avant que la base soit détruite.

Les cartes, les ennemis et les vagues sont des fichiers texte, rangés dans les dossiers `maps/` et `data/`.
