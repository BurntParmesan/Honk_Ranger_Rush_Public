// File Created: 10/22/2025
// Author: Michael Vogl
// A script representing a generic, most basic entity in the game. Think of this as the most basic makings of anythiing that exists in the Honk universe

// Ver 0.0.1: 10/22/2025: Michael Vogl
// +Base empty implementation for a thing without stats

// Ver 0.0.2: 21/01/2026: Felix Turgeon
// +Added JSON ignore attribute to Definition
public class HonkCore
{
    public HonkDefinition myDefinition;
    [Newtonsoft.Json.JsonIgnore]
    public virtual HonkDefinition Definition => myDefinition;
}