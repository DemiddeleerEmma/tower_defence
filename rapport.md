# Rapport – Tower Defence

## 1. Introduction

Ce projet a été réalisé en C# avec Avalonia UI dans le cadre du cours de Programmation orientée objet (POO).

Un Tower Defense est un jeu vidéo de stratégie où le joueur doit empêcher des vagues d'ennemis d'atteindre sa base, au bout d'un chemin. Pour y parvenir, il construit et améliore des tours défensives, sur des emplacements marqués le long du chemin. Chaque ennemi vaincu rapporte de l'argent qui permet d'acheter ou de renforcer des défenses.

Le jeu propose plusieurs types de tours, d'ennemis, un système de cartes tirées au sort, différentes stratégies et trois niveaux de difficulté (facile, moyen, difficile).

## 2. Fonctionnalité supplémentaire : les niveaux de difficulté

Avant de lancer une partie, le joueur choisit un niveau de difficulté : Facile, Moyen ou Difficile. Ce choix change trois choses :

|                             | Facile   | Moyen     | Difficile |
| --------------------------- | -------- | --------- | --------- |
| Nombre de vagues            | 8 vagues | 10 vagues | 12 vagues |
| Croissance des PV par vague | × 1,0    | × 1,2     | × 1,3     |
| Multiplicateur de score     | × 1      | × 2       | × 3       |

À chaque vague, les points de vie des ennemis sont multipliés par `1 + croissance × numéro de la vague`. Par exemple, à la 7ᵉ vague d'une partie en difficultée moyenne, les PV de l'ennemi seront multipliés par 1+7\*1,2 = 9,4.

À la fin d'une partie, le niveau choisi est enregistré avec le score et affiché dans le classement de l'écran d'accueil.

Les trois niveaux sont des instances `static readonly` de la classe `Difficulty`. Pour ajouter un niveau, il suffit d'écrire une ligne de code et un fichier de vagues.
