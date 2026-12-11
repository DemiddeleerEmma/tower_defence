# Rapport – Tower Defence

## 1. Introduction

J'ai réalisé ce projet en C# avec Avalonia UI, dans le cadre du cours de Programmation orientée objet (POO).

Un Tower Defense est un jeu vidéo de stratégie où le joueur doit empêcher des vagues d'ennemis d'atteindre sa base, au bout d'un chemin. Pour y parvenir, il construit et améliore des tours défensives, sur des emplacements marqués le long du chemin. Chaque ennemi vaincu rapporte de l'argent qui permet d'acheter ou de renforcer des défenses.

Mon jeu propose trois types de tours, trois types d'ennemis, six cartes tirées au sort, trois stratégies de ciblage et trois niveaux de difficulté.

## 2. Fonctionnalité supplémentaire : les niveaux de difficulté

Comme fonctionnalité supplémentaire, j'ai ajouté trois niveaux de difficulté. Avant de lancer une partie, le joueur choisit entre Facile, Moyen et Difficile. Ce choix change trois choses :

|                             | Facile   | Moyen     | Difficile |
| --------------------------- | -------- | --------- | --------- |
| Nombre de vagues            | 8 vagues | 10 vagues | 12 vagues |
| Croissance des PV par vague | × 1,0    | × 1,2     | × 1,3     |
| Multiplicateur de score     | × 1      | × 2       | × 3       |

À chaque vague, les points de vie des ennemis sont multipliés par `1 + croissance × numéro de la vague`, en comptant les vagues à partir de 0. Par exemple, à la 7ᵉ vague d'une partie en difficulté moyenne, les PV des ennemis sont multipliés par 1 + 1,2 × 6 = 8,2.

À la fin d'une partie, le niveau choisi est enregistré avec le score et affiché dans le classement de l'écran d'accueil.

J'ai défini les trois niveaux comme des instances `static readonly` de la classe `Difficulty`. Pour ajouter un niveau, il suffit donc d'écrire une ligne de code et un fichier de vagues.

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

Ce diagramme présente les classes principales de mon jeu.

`Game` est au centre : il contient la base, les tours et les ennemis, qui n'existent que pendant la partie (composition). La carte et le `WaveManager` lui sont fournis par `GameFactory`, qui assemble la partie (agrégation). La carte est composée de cases, et chaque case a un type (`TileType`).

Le `WaveManager` parcourt les vagues et demande à `EnemyFactory` de créer les ennemis à partir de leur `EnemyType`. Un ennemi peut subir des effets de statut via l'interface `IStatusEffect`, comme le ralentissement (`SlowEffect`) appliqué par la tour de givre.

`Tower` est une classe abstraite : chaque tour définit sa propre attaque (`Attack`) et sa propre amélioration (`ApplyUpgrade`). Pour choisir sa cible, une tour utilise une stratégie qui implémente `ITargetingStrategy`. Le joueur peut changer cette stratégie pendant la partie.

## 4. Diagramme de séquence

Ce diagramme montre un tick de la boucle de jeu, qui revient toutes les 50 ms. L'interface ne contient pas de logique de jeu : elle délègue tout à `Game.Update()`.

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

## 6. Design patterns

Un design pattern est une solution reconnue à un problème de conception qui revient souvent. Il décrit comment organiser les classes et leurs relations pour rendre le code plus souple et plus facile à faire évoluer.

### 6.1 Strategy

Une tour doit pouvoir choisir sa cible de plusieurs façons, et le joueur doit pouvoir changer ce choix pendant la partie. Si j'avais mis tous les cas dans `Tower` avec des `if`, la classe serait devenue lourde et j'aurais dû la modifier à chaque nouvelle façon de cibler.

J'ai donc mis chaque façon de cibler dans sa propre classe : `WeakestTargeting`, `ClosestToTowerTargeting` et `ClosestToBaseTargeting`. Ces classes implémentent toutes l'interface `ITargetingStrategy`. La tour garde sa stratégie et lui demande simplement quelle cible attaquer, sans savoir comment elle la choisit.

```csharp
interface ITargetingStrategy
{
    string Name { get; }
    Enemy SelectTarget(Tower tower, List<Enemy> candidates, Game game);
}
```

Pour changer de stratégie en cours de partie, il suffit de remplacer l'objet dans la propriété `Targeting` de la tour. Pour en ajouter une, il suffit d'écrire une nouvelle classe sans toucher aux tours, puis d'ajouter un bouton dans l'interface pour la proposer au joueur.

### 6.2 Factory

Le `WaveManager` ne connaît que le nom des ennemis, lu dans le fichier de vagues, et `MainWindow` doit afficher un bouton pour chaque tour. Si ces classes créaient elles-mêmes les objets avec `new`, elles devraient connaître toutes les classes concrètes.

J'ai donc confié la création des objets à des fabriques :

- `EnemyFactory` crée un ennemi à partir de son nom ;
- chaque tour a sa fabrique qui implémente `ITowerFactory`, et `TowerCatalog` les regroupe ;
- `GameFactory` assemble une partie complète : carte, chemin, vagues et base.

```csharp
interface ITowerFactory
{
    Tower Create(int x, int y);
}
```

La création se fait ainsi à un seul endroit. `MainWindow` crée les boutons d'achat à partir du catalogue, sans connaître les tours. Pour ajouter une tour, je n'ai donc pas besoin de modifier l'interface : il suffit d'écrire la classe et sa fabrique, puis de l'ajouter à `TowerCatalog`.

## 7. Principes SOLID

SOLID regroupe cinq principes de conception orientée objet qui rendent le code plus facile à comprendre, à maintenir et à faire évoluer. Voici comment je les ai appliqués.

### 7.1 Single Responsibility

Une classe ne doit avoir qu'une seule responsabilité.

Dans mon jeu, chaque classe a un rôle précis : `PathFinder` trouve le chemin, `ScoreCalculator` calcule le score, les loaders lisent les fichiers et les renderers dessinent. Si je change la façon de calculer le score, je ne touche qu'à `ScoreCalculator`.

### 7.2 Open/Closed

Une classe doit être ouverte à l'extension mais fermée à la modification : on doit pouvoir ajouter un comportement sans changer le code qui fonctionne déjà.

Pour ajouter une tour, il suffit d'écrire sa classe et sa fabrique, puis d'ajouter une ligne dans `TowerCatalog`. `Game` et `MainWindow` ne changent pas. Une nouvelle stratégie ou un nouvel effet s'écrit comme une classe qui implémente l'interface, sans modifier `Tower` ni `Enemy`. Il reste à l'utiliser : un bouton dans l'interface pour une stratégie, une tour qui applique l'effet. Pour ajouter un ennemi ou une vague, je modifie seulement les fichiers texte, sans toucher au C#.

### 7.3 Liskov Substitution

Un objet d'une classe enfant doit pouvoir remplacer un objet de la classe parent sans que le programme ne casse.

`Game` manipule une liste de `Tower` et appelle `Attack`, `Reload` ou `Upgrade` sans savoir s'il s'agit d'une `BasicTower`, d'une `ArrowTower` ou d'une `SlowTower`. Chaque tour respecte le même contrat, donc le jeu fonctionne avec n'importe laquelle.

### 7.4 Interface Segregation

Une classe ne doit pas être obligée d'implémenter des méthodes dont elle n'a pas besoin.

Mes interfaces sont petites et précises : `ITargetingStrategy` sert à choisir une cible, `IStatusEffect` à modifier un ennemi, `ITowerFactory` à créer une tour, et chaque loader ne lit qu'un type de fichier. Chaque classe n'implémente que les méthodes dont elle a besoin.

### 7.5 Dependency Inversion

Une classe doit dépendre d'abstractions (des interfaces), pas de classes concrètes.

Par exemple, `GameFactory` ne sait pas comment les fichiers sont lus. Elle reçoit dans son constructeur des objets qui implémentent `IMapLoader`, `IEnemyLoader` et `IWaveLoader` :

```csharp
public GameFactory(IMapLoader mapLoader, IEnemyLoader enemyLoader, IWaveLoader waveLoader)
```

Si je voulais lire les cartes depuis un fichier JSON, il me suffirait d'écrire une nouvelle classe qui implémente `IMapLoader`, sans modifier `GameFactory`. De la même façon, `Enemy` dépend de `IStatusEffect`, et `Tower` utilise `ITargetingStrategy` pour cibler. Seule la stratégie par défaut est choisie dans le constructeur de `Tower`.

Les implémentations concrètes des loaders et du stockage des scores (`TextMapLoader`, `TextScoreRepository`…) ne sont construites que dans `MainWindow` et `StartWindow`. Celles des fabriques de tours ne le sont que dans `TowerCatalog`.

## 8. Démonstration de l'extensibilité

Pour montrer que mon code est facile à étendre, voici comment ajouter un ennemi et une tour. Ces deux exemples ne font pas partie du jeu rendu : ils servent uniquement à illustrer la démarche.

### 8.1 Ajouter un ennemi

Il suffit d'ajouter une ligne dans `data/enemies.txt`. Les colonnes sont : nom, vitesse, force, défense, or et couleur.

```
Dragon;0.2;30;80;20;#FF8C00
```

Je peux ensuite utiliser le nom `Dragon` dans un fichier de vagues, sans modifier une seule ligne de C#.

### 8.2 Ajouter une tour et un effet de statut

Pour ajouter une tour poison, qui empoisonne sa cible et lui fait perdre des points de vie à chaque tick, il me faut quatre éléments.

D'abord, un nouvel effet qui implémente `IStatusEffect`. Il ne ralentit pas l'ennemi, mais lui inflige des dégâts à chaque mise à jour :

```csharp
class PoisonEffect : IStatusEffect
{
    private int damage_per_tick;
    private int remaining_ticks;

    public string Name { get { return "Poison"; } }
    public double SpeedMultiplier { get { return 1.0; } }
    public bool IsFinished { get { return remaining_ticks <= 0; } }

    public PoisonEffect(int damage_per_tick, int duration)
    {
        this.damage_per_tick = damage_per_tick;
        this.remaining_ticks = duration;
    }

    public void Update(Enemy enemy)
    {
        enemy.TakeDamage(damage_per_tick);
        remaining_ticks--;
    }
}
```

Ensuite, la tour, qui hérite de `Tower` et applique l'effet à sa cible :

```csharp
class PoisonTower : Tower
{
    private int poison_damage;

    public override string Color { get { return "#32CD32"; } }
    public override string Symbol { get { return "P"; } }

    public PoisonTower(int x, int y) : base("Poison", x, y, 2.0, 2, 15, 70)
    {
        this.poison_damage = 1;
    }

    public override void Attack(List<Enemy> inRange, Game game)
    {
        Enemy target = Targeting.SelectTarget(this, inRange, game);
        target.TakeDamage(Damage);
        target.AddEffect(new PoisonEffect(poison_damage, 40));
    }

    protected override void ApplyUpgrade()
    {
        poison_damage += 1;
    }
}
```

Puis sa fabrique :

```csharp
class PoisonTowerFactory : ITowerFactory
{
    public Tower Create(int x, int y)
    {
        return new PoisonTower(x, y);
    }
}
```

Enfin, une ligne dans le constructeur de `TowerCatalog` :

```csharp
factories.Add(new PoisonTowerFactory());
```

Le bouton d'achat apparaît automatiquement. `Enemy` applique déjà tous ses effets dans `Move()`, et `Game` retire déjà les ennemis morts, même s'ils meurent du poison. Aucune de ces deux classes n'est modifiée. Si une tour réempoisonne un ennemi déjà empoisonné, `AddEffect` remplace l'ancien effet par le nouveau au lieu de les cumuler.

## 9. Conclusion

Mon jeu répond aux exigences principales de la consigne : carte chargée depuis un fichier, trois types de tours (construction, amélioration, revente), trois types d'ennemis, vagues configurables, trois stratégies de ciblage, victoire et défaite, scores sauvegardés, et trois niveaux de difficulté comme fonctionnalité supplémentaire.

J'ai séparé le code en quatre dossiers (`Models`, `Logic`, `Loaders` et `Views`), ce qui rend la logique indépendante d'Avalonia. Grâce aux interfaces et à l'héritage, je peux ajouter des tours, des ennemis et des effets sans modifier `Game` (section 8).

Mon projet a aussi des limites : l'interface est écrite en code-behind et n'utilise pas MVVM, les boutons de stratégie et de difficulté sont écrits en dur, et les statistiques des tours sont dans le code. Pour l'améliorer, je décrirais les tours dans un fichier, comme les ennemis, et je passerais à MVVM.

Ce projet m'a surtout appris à organiser un programme en classes qui ont chacune un rôle clair, et à utiliser les interfaces pour le rendre facile à faire évoluer.
