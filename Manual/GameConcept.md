# Game Concept / Design Notes

<!-- TOC -->
  * [Overview](#overview)
  * [Core Gameplay Philosophy](#core-gameplay-philosophy)
  * [Colony Growth and Progression](#colony-growth-and-progression)
  * [Creatures and Biomes](#creatures-and-biomes)
  * [Population and Needs](#population-and-needs)
  * [Resources, Buildings and Production](#resources-buildings-and-production)
  * [Transport and the Two Game Modes](#transport-and-the-two-game-modes)
    * [Classic Mode](#classic-mode)
    * [Tumble Mode](#tumble-mode)
    * [Shared Economic Rules](#shared-economic-rules)
  * [Difficulty and Failure](#difficulty-and-failure)
  * [First Prototype Scope](#first-prototype-scope)
  * [Design Priorities](#design-priorities)
  * [Open Design Questions](#open-design-questions)
  * [Development Approach](#development-approach)
<!-- TOC -->

## Overview

LP is a cute, physics-based colony-building game about small, unusual creatures called Peeplets.

The player does not primarily manage buildings or production chains. Instead, they create an environment 
in which Peeplets can work, move, transport resources and overcome obstacles.

Peeplets are the center of the game. They can be equipped with tools and items that change how they 
interact with the world. A simple task may become easier, faster or even possible only when a Peep 
has the right equipment.

The visual style should be charming and lively. The game should have a strong **_Wuselfactor_**: even 
when the player is not actively doing anything, there should be interesting activity to watch.

However, it should not be merely an idle game or a screensaver. The main sense of progress should come from **growing and optimizing the colony**.


## Core Gameplay Philosophy

The player interacts with the world primarily by building structures, providing resources and equipping Peeplets.

Peeplets act autonomously. They attempt to perform their tasks using their available abilities and equipment.

Equipment can fundamentally change how a Peep interacts with the environment. Tools improve tasks, while special items may enable entirely new actions.

The player should focus on identifying obstacles and providing solutions rather than controlling individual movements.

Unassigned inhabitants can move around freely, adding life and activity to the colony.

The player should be able to watch the colony from different zoom levels:
- Close up: see the creatures, their animations, and their everyday activities.
- Far away: see the overall flow of the economy, such as wood moving between buildings or stone being transported upwards.


## Colony Growth and Progression

Progression has two complementary dimensions:

**Vertical progression – growing the colony**
- More inhabitants
- More buildings
- Better equipment
- More capable Peeplets
- More complex physical challenges

**Horizontal progression – expanding the world**
- Discovering and settling new biomes
- Encountering new species
- Unlocking new resources and production possibilities
- Exploring new ways to transport and manipulate resources

The colony remains the central focus. New biomes should feel like meaningful milestones in the development of the colony, rather than disconnected levels.

The intended progression combines both ideas: the colony grows as its center of activity, while access to new biomes provides important new goals and opportunities.

New biomes should build on resources and capabilities from earlier ones, similar to the progression in *The Settlers*.


## Creatures and Biomes

Different biomes are inhabited by different kinds of creatures.

Examples:
- Cliff creatures: small triangular birds
- Beach creatures: round snails
- Underwater creatures: diamond-shaped fish

The shapes and silhouettes should make the different species visually recognizable.

Peeplets should be visually distinguishable as individuals. Their appearance may vary through color variations, names and eventually other characteristics.

Individual Peeplets should be recognizable without requiring the player to inspect them through a UI.

Species are not necessarily restricted to their natural habitat. They can work in other biomes if the player provides an appropriate building or environment.

For example:
- Fish could work on land if housed in an aquarium
- Birds could work underwater if housed in a suitable terrarium

Some structures, however, are inherently biome-dependent. Trees, for example, cannot simply grow underwater.

New biomes should introduce new resources, animals, and mechanics. They should also create dependencies on resources from earlier biomes, encouraging the player to develop a connected economy.


## Population and Nests

Nests are the primary means of growing the population.

Each nest can produce exactly five Peeplets. The cost of placing additional nests increases progressively, making population growth an important decision.

The first nest is free. Subsequent nests require increasingly more resources. The exact cost progression is subject to balancing.

Peeplets are not disposable workers. Their equipment and individual identity make them valuable parts of the colony.


## Resources, Buildings and Production

The economy is based on resources and buildings.

Typical basic resources include:
- Wood
- Stone
- Food

Buildings perform their own production and store their own resources.

**Each Construction owns its own inventory and population storage.** This is an intentional part of the object model: a Construction should be a self-contained object with its own state and resources.

A shared or central storage system may still exist, but it should obtain resources from the inventories of individual Constructions. It does not replace the inventories owned by those Constructions.

Production is time-based.

A production process defines how long one execution takes. When a building is updated, it receives the elapsed time since its previous update:
- If enough time has passed for multiple executions, multiple production cycles are performed
- If only part of the required time has passed, production progress is retained
- Remaining time is carried over so that production does not lose time between updates

Buildings should not need to be updated every frame to produce the correct amount of resources.

Equipment can improve production, reduce the time required to complete a task or enable actions that would otherwise be impossible.

Buildings and their inventories remain important, but their primary purpose is to support the Peeplets and their interaction with the world.

- A Peep can break stone without a tool, but it takes considerably longer
- A Peep equipped with a pickaxe can mine stone much more efficiently
- A Peep without a suitable transport item cannot move resources upwards in certain situations
- A Peep equipped with a sling can launch resources upwards, allowing them to reach other constructions


## Physical Gameplay and Transport

**Physical gameplay is a fundamental part of LP.**

Resources and Peeplets interact with the environment through physics. Buildings, equipment and environmental objects influence how objects move through the world.

Peeplets may use equipment to transport resources, overcome obstacles or interact with otherwise inaccessible areas.

The player shapes the environment and provides tools, but does not directly control the physical movement of every resource or Peep.

Physical interactions should create opportunities for creative solutions, unexpected situations and entertaining outcomes.


## Difficulty and Failure

The initial approach should be forgiving.

If the colony does not have enough resources:
- Production should stop or slow down
- The player should have an opportunity to recover
- Shortages should not immediately cause inhabitants to die or the colony to become irrecoverable
  
Peeplets may struggle with tasks when they lack suitable equipment. These limitations should create opportunities for the player to improve the situation rather than immediately punish them.

Resource shortages and inefficient equipment should slow progress and encourage problem-solving.

The player should generally be able to recover from mistakes without losing the entire colony.

More demanding failure conditions could be introduced later as an optional or higher-difficulty experience.

The first version should prioritize understandable economic feedback and recoverable mistakes.


## First Prototype Scope

The project should start small. The goal is to find out whether the central gameplay loop is enjoyable before expanding the design.

The proposed first prototype consists of:

**Environment**
- One small cliff biome
- One Peep species
- A small, physics-based environment

**Resources**
- Wood
- Stone

**Buildings**
- Nest
- Wood-producing construction
- Stone-producing construction
- Storage
 
**Equipment**
- Basic tool for mining
- Sling for upward resource transport

**Gameplay**
- Spawn Peeplets from a nest
- Observe their autonomous behavior
- Allow Peeplets to perform tasks without equipment
- Equip Peeplets with tools
- Compare task efficiency with and without equipment
- Enable new physical interactions through equipment
- Produce, transport and store resources
- Build an additional nest

**Prototype questions**
1. Is it fun to watch Peeplets work autonomously?
2. Does equipment make Peeplets feel meaningfully different?
3. Does physical resource transport create interesting situations?
4. Does the player naturally discover problems that equipment can solve?
5. Is population growth meaningful when each Peep matters?


## Design Priorities

The following principles should guide future decisions:

- **Peeplets are the focus** - buildings, resources and systems exist primarily to support the Peeplets
- **Equipment changes capabilities** - items should ideally enable new interactions, not merely increase numerical efficiency
- **Physics is gameplay** - physical interactions should be meaningful, readable and entertaining
- **Autonomy is important** - peeplets should act independently without requiring constant micromanagement
- **Every Peep matters** - population growth should be deliberate, and individual Peeplets should be recognizable
- **Create interesting problems** - the player should discover obstacles and solve them by providing resources, equipment or infrastructure.
- **Keep the game forgiving** - inefficient Peeplets and resource shortages should create challenges, not irreversible failures.
- **Keep the scope manageable** - introduce systems only when they improve the core gameplay loop.
- **The world should feel alive** - movement, interactions and unexpected physical situations should create the Wuselfactor.


## Open Design Questions

These are ideas that have not yet been fully decided:

- How should the cost of additional nests progress?
- How should Peeplets acquire, use and exchange equipment?
- How much autonomy should Peeplets have when selecting or performing tasks?
- Which equipment should enable fundamentally new abilities?
- How should individual Peeplets be distinguished beyond color and names?
- How should biome progression introduce new challenges and equipment?
- How slow should production be to make Peeplets and equipment meaningful without making the game tedious?


## Development Approach

As much code as possible should be developed as C# libraries with tests. Code should (as always) be readable and
testable, and should have comments in place when necessary. 

I also want to create a developer manual, because I might leave the project and come back later. 
