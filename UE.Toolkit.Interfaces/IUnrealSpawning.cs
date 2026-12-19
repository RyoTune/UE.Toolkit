using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;

namespace UE.Toolkit.Interfaces;

/// <summary>
/// API for spawning new objects.
/// </summary>
public interface IUnrealSpawning
{
    /// <summary>
    /// Spawns an object with the given name (and optionally an owner)
    /// </summary>
    /// <param name="Name">Name of the object</param>
    /// <param name="Owner">The object's owner. This will bind the lifetime of this object to it's parent.</param>
    /// <typeparam name="TObject">Object type</typeparam>
    /// <returns>The new object if it was successfully created</returns>
    IUObject? SpawnObject<TObject>(string Name, IUObject? Owner) where TObject : unmanaged;
    
    /// <summary>
    /// Spawns an object with the given name and class (and optionally an owner)
    /// </summary>
    /// <param name="Name">Name of the object</param>
    /// <param name="Class">Object class</param>
    /// <param name="Owner">The object's owner. This will bind the lifetime of this object to it's parent.</param>
    /// <returns>The new object if it was successfully created</returns>
    IUObject? SpawnObject(string Name, IUClass Class, IUObject? Owner);
    
    /// <summary>
    /// Spawns an actor with the given name and class. This will be spawned into the current Play world if it exists.
    /// </summary>
    /// <param name="Name">Name of the actor</param>
    /// <typeparam name="TObject">Actor type</typeparam>
    /// <returns>The new actor if it was successfully created</returns>
    IUObject? SpawnActor<TObject>(string Name) where TObject : unmanaged;

    /// <summary>
    /// Spawns an actor with the given name and class. This will be spawned into the current Play world if it exists.
    /// </summary>
    /// <param name="Name">Name of the actor</param>
    /// <param name="Class">Actor type</param>
    /// <returns>The new actor if it was successfully created</returns>
    IUObject? SpawnActor(string Name, IUClass Class);
    
    /// <summary>
    /// Spawns an actor with the given name, class and transform. This will be spawned into the current Play world if it exists.
    /// </summary>
    /// <param name="Name">Name of the actor</param>
    /// <param name="Transform">Actor transform (position, rotation and scale)</param>
    /// <typeparam name="TObject">Actor type</typeparam>
    /// <returns>The new actor if it was successfully created</returns>
    IUObject? SpawnActor<TObject>(string Name, FTransform Transform) where TObject : unmanaged;
    
    /// <summary>
    /// Spawns an actor with the given name, class and transform. This will be spawned into the current Play world if it exists.
    /// </summary>
    /// <param name="Name">Name of the actor</param>
    /// <param name="Class">Object class</param>
    /// <param name="Transform">Actor transform (position, rotation and scale)</param>
    /// <returns>The new actor if it was successfully created</returns>
    IUObject? SpawnActor(string Name, IUClass Class, FTransform Transform);
    
    /// <summary>
    /// Spawns an actor with the given name, class and target world.
    /// </summary>
    /// <param name="Name">Name of the actor</param>
    /// <param name="World">World to put the actor in</param>
    /// <typeparam name="TObject">Actor type</typeparam>
    /// <returns>The new actor if it was successfully created</returns>
    IUObject? SpawnActor<TObject>(string Name, IUObject World) where TObject : unmanaged;
    
    /// <summary>
    /// Spawns an actor with the given name, class and target world.
    /// </summary>
    /// <param name="Name">Name of the actor</param>
    /// <param name="Class">Object class</param>
    /// <param name="World">World to put the actor in</param>
    /// <returns>The new actor if it was successfully created</returns>
    IUObject? SpawnActor(string Name, IUClass Class, IUObject World);
    
    /// <summary>
    /// Spawns an actor with the given name, class, target world and transform.
    /// </summary>
    /// <param name="Name">Name of the actor</param>
    /// <param name="World">World to put the actor in</param>
    /// <param name="Transform">Actor transform (position, rotation and scale)</param>
    /// <typeparam name="TObject">Actor type</typeparam>
    /// <returns>The new actor if it was successfully created</returns>
    IUObject? SpawnActor<TObject>(string Name, IUObject World, FTransform Transform) where TObject : unmanaged;

    /// <summary>
    /// Spawns an actor with the given name, class, target world and transform.
    /// </summary>
    /// <param name="Name">Name of the actor</param>
    /// <param name="Class">Object class</param>
    /// <param name="World">World to put the actor in</param>
    /// <param name="Transform">Actor transform (position, rotation and scale)</param>
    /// <returns>The new actor if it was successfully created</returns>
    IUObject? SpawnActor(string Name, IUClass Class, IUObject World, FTransform Transform);
    
    /// <summary>
    /// Find or load an object by it's filename. The object type is treated as UObject, and the constructed object
    /// will live for the lifetime of the game.
    /// </summary>
    /// <param name="Path">UE file path for the object</param>
    /// <returns>The new object if it was successfully created</returns>
    IUObject? LoadObject(string Path);

    /// <summary>
    /// Find or load an object by it's filename. The object type is treated as UObject
    /// </summary>
    /// <param name="Path">UE file path for the object</param>
    /// <param name="Outer">The object's owner. This will bind the lifetime of this object to it's parent.</param>
    /// <returns>The new object if it was successfully created</returns>
    IUObject? LoadObject(string Path, IUObject? Outer);
    
    /// <summary>
    /// Find or load an object by it's filename.
    /// </summary>
    /// <param name="Path">UE file path for the object</param>
    /// <param name="Outer">The object's owner. This will bind the lifetime of this object to it's parent.</param>
    /// <typeparam name="TObject">The object type</typeparam>
    /// <returns>The new object if it was successfully created</returns>
    IUObject? LoadObject<TObject>(string Path, IUObject? Outer) where TObject : unmanaged;
    
    /// <summary>
    /// Find or load an object by it's filename.
    /// </summary>
    /// <param name="Class">The object's owner. This will bind the lifetime of this object to it's parent.</param>
    /// <param name="Path">UE file path for the object</param>
    /// <param name="Outer">The object type</param>
    /// <returns>The new object if it was successfully created</returns>
    IUObject? LoadObject(IUClass Class, string Path, IUObject? Outer);
}