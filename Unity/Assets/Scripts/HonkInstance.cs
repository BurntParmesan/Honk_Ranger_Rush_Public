// File Created: 10/16/2025
// Author: Michael Vogl
// A script for the most basic instance of a honk entity. Think of this as the soul of something. There are things like rocks in the universe, but they're simple things—not creatures. This thing—a creature of sorts—is a special kind of entity: it has a soul. This soul is generic and actual stats and such will be implemented by enemies and players. What do players and enemies—all living things—have in common?

// Ver 0.0.1: 10/16/2025: Michael Vogl
// +Wrote HonkInstance class
using UnityEngine;

public class HonkInstance : HonkEntity
{
    // HonkObject might be null if this Instance does not inhabit a physical shell (an Object). 
    public HonkObject? honkObject               { get; set; } = null;
    public bool shouldRespawn                   { get; set; } = false;
}
