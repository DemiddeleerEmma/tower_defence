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

## 3. Diagramme de classes

```mermaid
classDiagram
direction TB

    class Game {
        -int gold
        -int kill_points
        +Update()
        +BuildTower(tower) bool
        +UpgradeTower(tower) bool
        +SellTower(tower)
        +IsWon() bool
        +IsLost() bool
    }
    class Map {
        -string name
        +GetTile(x, y) Tile
    }
    class Tile {
        -int x
        -int y
    }
    class TileType {
        <<enumeration>>
        Grass
        Path
        Buildable
        Spawn
        Base
    }
    class Base {
        -int hit_point
        +TakeDamage(damage)
        +IsDestroyed() bool
    }
    class WaveManager {
        +Update(enemiesAlive) Enemy
        +IsFinished() bool
    }
    class Wave {
        -int spawn_delay
        +GetEnemyName(index) string
    }
    class EnemyType {
        -string name
        -double speed
        -int strength
        -int defense
        -int drop_value
    }
    class EnemyFactory {
        +Create(name, healthMultiplier) Enemy
    }
    class Enemy {
        -int defense
        -double speed
        -double progress
        +Move()
        +TakeDamage(damage)
        +AddEffect(effect)
        +IsDead() bool
    }
    class IStatusEffect {
        <<interface>>
        +Name string
        +SpeedMultiplier double
        +IsFinished bool
        +Update(enemy)
    }
    class SlowEffect {
        -double factor
        -int remaining_ticks
    }
    class Tower {
        <<abstract>>
        -int damage
        -int cooldown
        -int level
        -int cost
        +Attack(inRange, game)*
        #ApplyUpgrade()*
        +Upgrade()
        +CanUpgrade() bool
    }
    class BasicTower
    class ArrowTower {
        -int shots_per_fire
    }
    class SlowTower {
        -double slow_factor
    }
    class ITargetingStrategy {
        <<interface>>
        +Name string
        +SelectTarget(tower, candidates, game) Enemy
    }
    class WeakestTargeting
    class ClosestToTowerTargeting
    class ClosestToBaseTargeting

    Game "1" *-- "1" Base
    Game "1" *-- "0..*" Tower
    Game "1" *-- "0..*" Enemy
    Game "1" o-- "1" Map
    Game "1" o-- "1" WaveManager
    Map "1" *-- "*" Tile
    Tile --> TileType
    WaveManager "1" o-- "*" Wave
    WaveManager --> EnemyFactory
    EnemyFactory "1" o-- "*" EnemyType
    EnemyFactory ..> Enemy : crée
    Enemy "1" o-- "0..*" IStatusEffect
    IStatusEffect <|.. SlowEffect
    Tower <|-- BasicTower
    Tower <|-- ArrowTower
    Tower <|-- SlowTower
    SlowTower ..> SlowEffect : applique
    Tower --> ITargetingStrategy : cible avec
    Tower ..> Enemy : attaque
    ITargetingStrategy <|.. WeakestTargeting
    ITargetingStrategy <|.. ClosestToTowerTargeting
    ITargetingStrategy <|.. ClosestToBaseTargeting
```

Ce diagramme présente les classes principales du jeu.

`Game` est au centre : il contient la base, les tours et les ennemis, qui n'existent que pendant la partie (composition). La carte et le `WaveManager` lui sont fournis par `GameFactory`, qui assemble la partie (agrégation). La carte est composée de cases, et chaque case a un type (`TileType`).

Le `WaveManager` parcours les vagues et demande à `EnemyFactory` de créer les ennemis à partir de leur `EnemyType`. Un ennemi peut subir des effets de statut via l'interface `IStatusEffect`, comme le ralentissement (`SlowEffect`) appliqué par la tour de givre.

`Tower` est une classe abstraite : chaque tour définit sa propre attaque (`Attack`) et sa propre amélioration (`ApplyUpgrade`). Pour choisir sa cible, une tour utilise une stratégie qui implémente `ITargetingStrategy`. Le joueur peut changer cette stratégie pendant la partie.

## 4. Diagramme de séquence

Ce diagramme montre un tick de la boucle de jeu, qui revient toutes les 50 ms. L'interface délègue tout à `Game.Update()`.

```mermaid
sequenceDiagram
    autonumber
    participant Timer as DispatcherTimer
    participant UI as MainWindow
    participant G as Game
    participant WM as WaveManager
    participant EF as EnemyFactory
    participant E as Enemy
    participant T as Tower
    participant S as ITargetingStrategy
    participant B as Base

    Timer->>UI: Tick (toutes les 50 ms)
    UI->>G: Update()

    Note over G: Apparition
    G->>WM: Update(enemiesAlive)
    opt un ennemi doit apparaître
        WM->>EF: Create(name, healthMultiplier)
        EF-->>WM: Enemy
        WM-->>G: Enemy
    end

    Note over G: Déplacement
    loop pour chaque ennemi
        G->>E: Move()
        E->>E: Update de chaque effet de statut
        opt l'ennemi atteint la base
            G->>B: TakeDamage(strength)
            Note over G: l'ennemi est retiré de la partie
        end
    end

    Note over G: Tirs des tours
    loop pour chaque tour
        G->>T: Reload()
        alt tour prête et ennemi à portée
            G->>T: Attack(inRange, game)
            T->>S: SelectTarget(tower, inRange, game)
            S-->>T: ennemi ciblé
            T->>E: TakeDamage(damage)
            opt tour de givre
                T->>E: AddEffect(SlowEffect)
            end
            G->>T: ResetCooldown()
        end
    end

    Note over G: Ennemis morts
    loop pour chaque ennemi mort
        G->>G: ajoute l'or et les points puis retire l'ennemi
    end

    G-->>UI: fin de Update()
    UI->>UI: DrawGame() et UpdatePanels()
    alt IsLost()
        UI->>UI: EndGame défaite
    else IsWon()
        UI->>UI: EndGame victoire
    end
```

À chaque tick, `MainWindow` appelle `Game.Update()`, qui enchaîne quatre phases :

1. **Apparition** : `Game` demande au `WaveManager` s'il faut faire apparaître un ennemi. Si le délai est écoulé, le `WaveManager` le fait créer par `EnemyFactory`.
2. **Déplacement** : chaque ennemi avance le long du chemin avec `Move()`. Un ennemi qui atteint la base lui inflige des dégâts, puis il est retiré.
3. **Tirs** : chaque tour se recharge. Si elle est prête et qu'un ennemi est à portée, elle attaque. La cible est choisie par sa stratégie de ciblage.
4. **Nettoyage** : les ennemis morts sont retirés et rapportent de l'or et des points au joueur.

Enfin, `MainWindow` redessine l'écran, puis vérifie si la partie est gagnée ou perdue.

## 5. Diagramme d'activité

Ce diagramme décrit le déroulement d'une partie, du point de vue du joueur.

```mermaid
flowchart TD
    debut((●)) --> accueil[Afficher l'accueil]
    accueil --> choix[Choisir la difficulté]
    choix --> lancer[Lancer la partie]
    lancer --> preparer[Préparer la défense]
    preparer --> vague[Repousser la vague]
    vague --> test{" "}
    test -- "[base détruite]" --> defaite[Défaite]
    test -- "[vagues restantes]" --> preparer
    test -- "[dernière vague repoussée]" --> victoire[Victoire]
    defaite --> fusion{" "}
    victoire --> fusion
    fusion --> score[Enregistrer le score]
    score --> retour[Revenir à l'accueil]
    retour --> fin((◉))
```

La partie commence sur l'écran d'accueil, où le joueur choisit la difficulté puis lance le jeu. Il prépare ensuite sa défense et repousse la vague d'ennemis. Si la base est détruite, la partie est perdue. S'il reste des vagues, le joueur retourne à la préparation, et s'il vient de repousser la dernière vague, il gagne. Dans les deux cas, le score est enregistré avant le retour à l'accueil.
