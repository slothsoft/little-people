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

**LP** is a cute colony-building and resource-management game about small, unusual creatures living in different biomes.

The central experience combines:
- Growing and developing a colony.
- Managing resources and production chains.
- Watching little creatures move around and work.
- Optimizing the economy and the flow of resources.
- Gradually expanding into new biomes with new species, resources, animals, and mechanics.

The visual style should be charming and lively. The game should have a strong **_Wuselfactor_**: even when the player is not actively doing anything, there should be interesting activity to watch.

However, it should not be merely an idle game or a screensaver. The main sense of progress should come from **growing and optimizing the colony**.

The general inspiration is closer to the early _Settlers_ games than to a traditional real-time strategy game.


## Core Gameplay Philosophy

The player does not directly control individual creatures.

Instead, the player:
- Builds structures
- Assigns inhabitants to workplaces
- Establishes production chains
- Organizes the flow of resources
- Expands the colony and unlocks new possibilities

Once assigned, inhabitants work autonomously. The player should not have to micromanage every individual action.

Unassigned inhabitants can move around freely, adding life and activity to the colony.

The player should be able to watch the colony from different zoom levels:
- Close up: see the creatures, their animations, and their everyday activities.
- Far away: see the overall flow of the economy, such as wood moving between buildings or stone being transported upwards.


## Colony Growth and Progression

Progression has two complementary dimensions:

**Vertical progression – growing the colony**
- More inhabitants
- More buildings
- Greater production capacity
- More complex production chains
- Better organization and optimization

**Horizontal progression – expanding the world**
- Discovering and settling new biomes.
- Encountering new species.
- Unlocking new resources and production possibilities.
- Introducing new mechanics and specializations.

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

Species are not necessarily restricted to their natural habitat. They can work in other biomes if the player provides an appropriate building or environment.

For example:
- Fish could work on land if housed in an aquarium
- Birds could work underwater if housed in a suitable terrarium

Some structures, however, are inherently biome-dependent. Trees, for example, cannot simply grow underwater.

New biomes should introduce new resources, animals, and mechanics. They should also create dependencies on resources from earlier biomes, encouraging the player to develop a connected economy.


## Population and Needs

Inhabitants are assigned to workplaces and perform their jobs autonomously.

The player should initially assign inhabitants manually. Later in the game, it may become possible to delegate this task to a manager or another automation system.

This creates a gradual progression from hands-on colony management to more advanced organization.

Population needs may become more demanding as the colony develops.

Possible progression:
- Basic food
- Processed food, such as bread
- Additional needs such as clothing, toys or jewelry

The goal is to create interesting economic progression without turning the game into an endless sequence of additional farms and production chains.

The exact needs system is still open for design.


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


## Transport and the Two Game Modes

Little People currently has two game modes under consideration:

1. **Classic Mode**
2. **Tumble Mode**

Both modes share the same economic system. They differ in how resources are physically transported between buildings.

The distinction between a resource and its physical representation already exists in the code architecture. The shared game logic handles resources and transport concepts, while the game mode determines how transport is simulated.

### Classic Mode

Classic Mode is a side-view colony-building game set on a cliff.

Buildings are connected by slides or chutes. Gravity moves resources from one building to another.

The transport system simulates the resource's position along the slide. Once the resource reaches its destination, it is transferred into the target Construction's inventory.

The intended experience is a clear, readable flow of resources through the colony.

### Tumble Mode

Tumble Mode experiments with a physics-based approach.

Resources are represented by physical objects that are launched from buildings and interact with the environment.

The player can influence their paths using objects such as:
- Trampolines
- Funnels
- Bouncing balls
- Other physical routing elements

When a resource reaches a target building, a collision can deposit it into that building's inventory.

This mode is more experimental and playful. The physical movement of resources is an important part of the experience.

### Shared Economic Rules

The two modes should use the same underlying production, resource, and inventory rules.

Only the transport simulation differs.

An example of the intended capacity behavior:

- In Classic Mode, a producer should stop producing when the relevant storage is full
- In Tumble Mode, a resource may still be launched. If the target storage cannot accept it, the physical object should bounce off and continue falling

This is an intended design direction; the exact implementation and edge cases can be refined later.


## Difficulty and Failure

The initial approach should be forgiving.

If the colony does not have enough resources:
- Production should stop or slow down
- The player should have an opportunity to recover
- Shortages should not immediately cause inhabitants to die or the colony to become irrecoverable

More demanding failure conditions could be introduced later as an optional or higher-difficulty experience.

The first version should prioritize understandable economic feedback and recoverable mistakes.


## First Prototype Scope

The project should start small. The goal is to find out whether the central gameplay loop is enjoyable before expanding the design.

The proposed first prototype consists of:

**Environment**
- A small cliff colony
- One creature species

**Resources**
- Wood
- Stone
- Food

**Buildings**
- Woodcutter
- Quarry
- Storage

**Gameplay**
- Manually assign inhabitants to workplaces
- Let assigned inhabitants work autonomously
- Show inhabitants moving around and performing their jobs
- Produce and transport resources
- Give the player a concrete initial goal: build a second nest

This prototype should test the basic loop:

1. Assign inhabitants
2. Produce resources
3. Transport and store resources
4. Use resources to expand the colony
5. Grow the population and production capacity

Only add more systems when they make this loop more interesting.


## Design Priorities

The following principles should guide future decisions:

- **Keep the scope manageable.** Prefer a small, playable prototype over a large collection of unfinished systems.
- **Colony growth is the main progression driver.** New buildings and inhabitants should feel meaningful.
- **Optimization should be rewarding.** The player should have interesting decisions about production, resource flow, and capacity.
- **The world should feel alive.** Creature movement and visible resource transport are important parts of the experience.
- **Avoid unnecessary micromanagement.** Assign inhabitants and let them work autonomously.
- **Keep mistakes recoverable.** Shortages should initially slow progress rather than destroy the colony.
- **Preserve the shared economy.** Classic and Tumble should remain different transport simulations built on the same economic foundations.
- **Challenge complexity.** New mechanics should contribute to the core experience, not exist merely because they are possible to implement.


## Open Design Questions

These are ideas that have not yet been fully decided:

- How exactly should population needs evolve?
- Which needs beyond food are worth introducing?
- How should management and worker-assignment automation be unlocked?
- How should new biomes be unlocked and connected economically?
- How should storage capacity be configured and balanced?
- How much complexity should Tumble Mode add beyond the shared economic simulation?
- Which additional production chains genuinely improve the gameplay?

These questions should be answered through prototyping where possible, rather than designing every system in advance.


## Development Approach

As much code as possible should be developed as C# libraries with tests. Code should (as always) be readable and
testable, and should have comments in place when necessary. 

I also want to create a developer manual, because I might leave the project and come back later. 
