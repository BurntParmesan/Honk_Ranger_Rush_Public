// File Created: 10/16/2025
// Author: Michael Vogl
// A script for the most basic instance of a honk entity. Think of this as the soul of something.
// There are things like rocks in the universe, but they're simple things—not creatures.
// This thing—a creature of sorts—is a special kind of entity: it has a soul. This soul is generic
// and actual stats and such will be implemented by enemies and players. What do players
// and enemies—all living things—have in common?

// Ver 0.0.1: 10/16/2025: Michael Vogl
// +Wrote HonkInstance class
//
// Ver 0.0.2: 20/10/2025: Felix Turgeon
// +Added inventory as a generic instance trait so enemies can hold stuff
//
// Ver 0.0.3: 22/10/2025: Michael Vogl
// +Added myDefinition to mirror the way ItemInstance works
//
// Ver 0.0.4: 22/10/2025: Michael Vogl
// +Removed myDefinition and migrated it to HonkCore
//
// Ver 0.0.5: 23/10/2025: Michael Vogl
// +Added constructor which initializes myDefinition

// Ver 0.0.6: 27/10/2025: Felix Turgeon
// +Added initializer to active attacks, as the entity stats constructor never gets called

// Ver. 0.0.7: 14/11/2025: Michael Vogl
// +Cleaned up code for code reviewusing System.Collections.Generic;
public class HonkInstance : HonkEntity
{
    // HonkObject might be null if this Instance does not inhabit a physical shell (an Object). 
    public HonkObject? honkObject                       { get; set; } = null;
    public HonkInstance(HonkDefinition newDefinition)   
    { 
        base.myDefinition = newDefinition;
        base.entityStats = myDefinition.defaultStats;
        base.entityStats.activeAttacks = new List<DamageData>();
    }

    // Inventory
    public Inventory inventory;
    public virtual void InitInventory() { }
}
