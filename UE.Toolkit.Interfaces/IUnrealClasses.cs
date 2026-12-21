using UE.Toolkit.Core.Types.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

// ReSharper disable InconsistentNaming

namespace UE.Toolkit.Interfaces;

/// <summary>
/// API for functionality related to Unreal classes.
/// </summary>
public interface IUnrealClasses : IUnrealClassesInternal, ITypeReflection
{
    
    #region Class/Struct Getters
    
    /// <summary>
    /// Get the type information for a specified object. If this class has no type info, this will return null.
    /// This method works any type derived from UObject, which will be any type prefixed with U or A.
    /// </summary>
    /// <param name="Value">Type information for the specified object type.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>If the type information exists.</returns>
    public bool GetClassInfoFromClass<TObject>(out IUClass? Value) where TObject : unmanaged;
    
    /// <summary>
    /// Get the type information for a specified object. If this class has no type info, this will return null.
    /// This method works any type derived from UObject, which will be any type prefixed with U or A.
    /// </summary>
    /// <param name="Name">Name of the object type.</param>
    /// <param name="Value">Type information for the object type with the given name.</param>
    /// <returns>If the type information exists.</returns>
    public bool GetClassInfoFromName(string Name, out IUClass? Value);
    
    /// <summary>
    /// Get the type information for a specified object. If this struct has no type info, this will return null.
    /// This method works on types that are prefixed with F.
    /// </summary>
    /// <param name="Value">Type information for the specified object type.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>If the type information exists.</returns>
    public bool GetScriptStructInfoFromType<TObject>(out IUScriptStruct? Value) where TObject : unmanaged;
    
    /// <summary>
    /// Get the type information for a specified object. If this struct has no type info, this will return null.
    /// This method works on types that are prefixed with F.
    /// </summary>
    /// <param name="Name">Name of the object type.</param>
    /// <param name="Value">Type information for the object type with the given name.</param>
    /// <returns>If the type information exists.</returns>
    public bool GetScriptStructInfoFromName(string Name, out IUScriptStruct? Value);
    
    /// <summary>
    /// Get the type information for a specified object. If this enum has no type info, this will return null.
    /// This method works on types that are prefixed with E.
    /// </summary>
    /// <param name="Value">Type information for the specified object type.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>If the type information exists.</returns>
    public bool GetEnumInfoFromType<TObject>(out IUEnum? Value) where TObject : unmanaged;
    
    /// <summary>
    /// Get the type information for a specified object. If this enum has no type info, this will return null.
    /// This method works on types that are prefixed with E.
    /// </summary>
    /// <param name="Name">Name of the object type.</param>
    /// <param name="Value">Type information for the object type with the given name.</param>
    /// <returns>If the type information exists.</returns>
    public bool GetEnumInfoFromName(string Name, out IUEnum? Value);
    
    #endregion
    
    #region Struct Field Extension Methods (parented to object)
    
    /// <summary>
    /// Listen for the creation of an object's class, then extend it's allocation size and call a custom constructor
    /// after the existing constructor has executed.
    /// </summary>
    /// <param name="ExtraSize">Number of bytes to increase the allocation size of object instances by.</param>
    /// <param name="callback">A custom constructor to call after the original constructor</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <remarks>
    /// The extension is only created for the specific object type. If a struct/class inherits from this class, it
    /// won't receive an extension.
    /// </remarks>
    public void AddExtension<TObject>(uint ExtraSize, Action<ToolkitUObject<TObject>> callback) 
        where TObject: unmanaged;
    
    /// <summary>
    /// Listen for the creation of an object's class, then call a custom constructor after the existing constructor
    /// has executed.
    /// </summary>
    /// <param name="callback">A custom constructor to call after the original constructor</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    public void AddConstructor<TObject>(Action<ToolkitUObject<TObject>> callback)
        where TObject : unmanaged => AddExtension(0, callback);

    /// <summary>
    /// Add an Int8 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI8Property<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddI8Property(typeof(TObject).Name, Name, Offset, out Out);
 
    /// <summary>
    /// Add an Int8 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI8Property(string Class, string Name, int Offset, out IFProperty? Out);
    
    /// <summary>
    /// Add a Int16 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI16Property<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddI16Property(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add an Int16 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI16Property(string Class, string Name, int Offset, out IFProperty? Out);
    
    /// <summary>
    /// Add a Int32 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI32Property<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddI32Property(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add an Int32 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI32Property(string Class, string Name, int Offset, out IFProperty? Out);
    
    /// <summary>
    /// Add a Int64 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI64Property<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddI64Property(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add an Int64 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI64Property(string Class, string Name, int Offset, out IFProperty? Out);
    
    /// <summary>
    /// Add a UInt8 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU8Property<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddU8Property(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add an UInt8 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU8Property(string Class, string Name, int Offset, out IFProperty? Out);
    
    /// <summary>
    /// Add a UInt16 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU16Property<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddU16Property(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add an UInt16 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU16Property(string Class, string Name, int Offset, out IFProperty? Out);
    
    /// <summary>
    /// Add a UInt32 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU32Property<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddU32Property(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add an UInt32 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU32Property(string Class, string Name, int Offset, out IFProperty? Out);
    
    /// <summary>
    /// Add a UInt64 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU64Property<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddU64Property(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add an UInt64 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU64Property(string Class, string Name, int Offset, out IFProperty? Out);
    
    /// <summary>
    /// Add a float property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddF32Property<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddF32Property(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add a float property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddF32Property(string Class, string Name, int Offset, out IFProperty? Out);

    /// <summary>
    /// Add a double property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddF64Property<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddF64Property(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add a double property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddF64Property(string Class, string Name, int Offset, out IFProperty? Out);

    /// <summary>
    /// Add a C-style boolean to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddCBoolProperty<TObject>(string Name, int Offset, out IFBoolProperty? Out) where TObject : unmanaged
        => AddCBoolProperty(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add a C-style boolean to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddCBoolProperty(string Class, string Name, int Offset, out IFBoolProperty? Out);
    
    /// <summary>
    /// Add a bitflag-style boolean to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Byte offset of the new field.</param>
    /// <param name="Bit">Bit offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddBitBoolProperty<TObject>(string Name, int Offset, int Bit, out IFBoolProperty? Out) where TObject : unmanaged
        => AddBitBoolProperty(typeof(TObject).Name, Name, Offset, Bit, out Out);    
    
    /// <summary>
    /// Add a bitflag-style boolean to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class.</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Bit">Bit offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddBitBoolProperty(string Class, string Name, int Offset, int Bit, out IFBoolProperty? Out);

    /// <summary>
    /// Add a by-value struct to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddStructProperty<TObject, TField>(string Name, int Offset, out IFStructProperty? Out)
        where TObject : unmanaged
        where TField : unmanaged
        => AddStructProperty<TField>(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add a by-value struct to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddStructProperty<TField>(string Class, string Name, int Offset, out IFStructProperty? Out)
        where TField : unmanaged;

    /// <summary>
    /// Add a by-reference class in the form of a raw pointer to the object's class with the specified name and offset.
    /// This will make the field exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddObjectProperty<TObject, TField>(string Name, int Offset, out IFObjectProperty? Out)
        where TObject : unmanaged
        where TField : unmanaged
        => AddObjectProperty<TField>(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add a by-reference class in the form of a raw pointer to the object's class with the specified name and offset.
    /// This will make the field exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddObjectProperty<TField>(string Class, string Name, int Offset, out IFObjectProperty? Out)
        where TField : unmanaged;
    
    /// <summary>
    /// Add a by-reference class in the form of a type-safe pointer to the object's class with the specified name and offset.
    /// This will make the field exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddClassProperty<TObject, TField>(string Name, int Offset, out IFClassProperty? Out)
        where TObject : unmanaged
        where TField : unmanaged
        => AddClassProperty<TField>(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add a by-reference class in the form of a type-safe pointer to the object's class with the specified name and offset.
    /// This will make the field exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddClassProperty<TField>(string Class, string Name, int Offset, out IFClassProperty? Out)
        where TField : unmanaged;
    
    /// <summary>
    /// Add a FName to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddNameProperty<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddNameProperty(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add a FName to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddNameProperty(string Class, string Name, int Offset, out IFProperty? Out);
    
    /// <summary>
    /// Add a FString to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddStringProperty<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddStringProperty(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add a FString to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddStringProperty(string Class, string Name, int Offset, out IFProperty? Out);

    /// <summary>
    /// Add a FText to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddTextProperty<TObject>(string Name, int Offset, out IFProperty? Out) where TObject : unmanaged
        => AddTextProperty(typeof(TObject).Name, Name, Offset, out Out);
    
    /// <summary>
    /// Add a FText to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddTextProperty(string Class, string Name, int Offset, out IFProperty? Out);

    /// <summary>
    /// Add a Array (TArray) containing elements of the property defined in Inner to the object's class with the
    /// specified name and offset. This will make the field exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Inner">The inner property used for each entry in the array.</param>
    /// <param name="Property">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddArrayProperty<TObject>(string Name, int Offset, IFProperty Inner, out IFArrayProperty? Property)
        where TObject : unmanaged => AddArrayProperty(typeof(TObject).Name, Name, Offset, Inner, out Property);

    /// <summary>
    /// Add a Array (TArray) containing elements of the property defined in Inner to the object's class with the
    /// specified name and offset. This will make the field exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Inner">The inner property used for each entry in the array.</param>
    /// <param name="Property">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddArrayProperty(string Class, string Name, int Offset, IFProperty Inner,
        out IFArrayProperty? Property);

    /// <summary>
    /// Add a map (TMap) with it's key and value types defined in Key and Value, and with the
    /// specified name and offset. This will make the field exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Key">The property used for each key in the map.</param>
    /// <param name="Value">The property used for each value in the map.</param>
    /// <param name="Property">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddMapProperty<TObject>(string Name, int Offset,
        IFProperty Key, IFProperty Value, out IFMapProperty? Property) where TObject : unmanaged
        => AddMapProperty(typeof(TObject).Name, Name, Offset, Key, Value, out Property);
    
    /// <summary>
    /// Add a map (TMap) with it's key and value types defined in Key and Value, and with the
    /// specified name and offset. This will make the field exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Key">The property used for each key in the map.</param>
    /// <param name="Value">The property used for each value in the map.</param>
    /// <param name="Property">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddMapProperty(string Class, string Name, int Offset,
        IFProperty Key, IFProperty Value, out IFMapProperty? Property);

    /// <summary>
    /// Add an enum (UEnum) to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Property">Return value.</param>
    /// <typeparam name="TOwner">Object type.</typeparam>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddEnumProperty<TOwner, TField>(string Name, int Offset, out IFEnumProperty? Property)
        where TOwner : unmanaged
        where TField : unmanaged
        => AddEnumProperty<TField>(typeof(TOwner).Name, Name, Offset, out Property);
    
    
    /// <summary>
    /// Add an enum (UEnum) to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Class">Name of the class</param>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Property">Return value.</param>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddEnumProperty<TField>(string Class, string Name, int Offset, out IFEnumProperty? Property)
        where TField : unmanaged;
    
    #endregion
    
    #region Struct Field Extension Methods (no parent)
    
    /// <summary>
    /// Add an Int8 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI8Property(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a Int16 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI16Property(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a Int32 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI32Property(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a Int64 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddI64Property(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a UInt8 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU8Property(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a UInt16 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU16Property(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a UInt32 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU32Property(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a UInt64 property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddU64Property(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a float property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddF32Property(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a double property to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddF64Property(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a C-style boolean to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddCBoolProperty(string Name, int Offset, out IFBoolProperty? Out);
    
    /// <summary>
    /// Add a bitflag-style boolean to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Byte offset of the new field.</param>
    /// <param name="Bit">Bit offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddBitBoolProperty(string Name, int Offset, int Bit, out IFBoolProperty? Out);
    
    /// <summary>
    /// Add a by-value struct to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddStructProperty<TField>(string Name, int Offset, out IFStructProperty? Out)
        where TField : unmanaged;
    
    /// <summary>
    /// Add a by-value struct to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="TypeName">Field type.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddStructProperty(string Name, string TypeName, int Offset, out IFStructProperty? Out);
    
    /// <summary>
    /// Add a by-reference struct to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// This is constructed as an ObjectProperty, but with the object type set to a UScriptStruct instead of a UClass
    /// to make the underlying table in a DataTable viewable by the type reflection system (big hack, but needed for
    /// data table debugging tools).
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="TypeName">Field type.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddStructProperty_DataTableSpecial(string Name, string TypeName, int Offset, out IFObjectProperty? Out);
    
    /// <summary>
    /// Add a by-value struct to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddObjectProperty<TField>(string Name, int Offset, out IFObjectProperty? Out)
        where TField : unmanaged;
    
    /// <summary>
    /// Add a by-value struct to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="TypeName">Field type.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddObjectProperty(string Name, string TypeName, int Offset, out IFObjectProperty? Out);
    
    /// <summary>
    /// Add a FName to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddNameProperty(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a FString to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddStringProperty(string Name, int Offset, out IFProperty? Out) ;
    
    /// <summary>
    /// Add a FText to the object's class with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Out">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddTextProperty(string Name, int Offset, out IFProperty? Out) ;

    /// <summary>
    /// Add a Array (TArray) containing elements of the property defined in Inner to the object's class with the
    /// specified name and offset. This will make the field exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Inner">The inner property used for each entry in the array.</param>
    /// <param name="Property">Return value.</param>
    /// <typeparam name="TObject">Object type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddArrayProperty(string Name, int Offset, IFProperty Inner, out IFArrayProperty? Property);
    
    
    /// <summary>
    /// Add a map (TMap) with it's key and value types defined in Key and Value, and with the
    /// specified name and offset. This will make the field exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Key">The property used for each key in the map.</param>
    /// <param name="Value">The property used for each value in the map.</param>
    /// <param name="Property">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddMapProperty(string Name, int Offset,
        IFProperty Key, IFProperty Value, out IFMapProperty? Property);
    
    /// <summary>
    /// Add an enum (UEnum) with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Property">Return value.</param>
    /// <typeparam name="TField">Field type.</typeparam>
    /// <returns>True if the property was created successfully</returns>
    public bool AddEnumProperty<TField>(string Name, int Offset, out IFEnumProperty? Property)
        where TField : unmanaged;

    /// <summary>
    /// Add an enum (UEnum) with the specified name and offset. This will make the field
    /// exposable to blueprints and Object XML.
    /// </summary>
    /// <param name="Name">Name of the new field.</param>
    /// <param name="TypeName">Typename of the enum.</param>
    /// <param name="Offset">Offset of the new field.</param>
    /// <param name="Property">Return value.</param>
    /// <returns>True if the property was created successfully</returns>
    public bool AddEnumProperty(string Name, string TypeName, int Offset, out IFEnumProperty? Property);
    
    #endregion

    #region Add Function Parameter Methods

    /// <summary>
    /// Adds an Int8 parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddI8Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds an Int16 parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddI16Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds an Int32 parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddI32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds an Int64 parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddI64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds an UInt8 parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddU8Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds an UInt16 parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddU16Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds an UInt32 parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddU32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds an UInt64 parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddU64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds a float parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddF32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds a double parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddF64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
 
    /// <summary>
    /// Adds a C-style parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddCBoolParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds a bitflag-style parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddBitBoolParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds a <b>by-reference</b> struct parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddStructParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        Type CSharpType, out IFProperty? Out);
    
    /// <summary>
    /// Adds a by-reference object parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddObjectParameter(IUFunction function, string Name, PropertyFuncParam ParamType, 
        Type? CSharpType, out IFProperty? Out);
    
    /// <summary>
    /// Adds a by-reference class parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddClassParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);    
    
    /// <summary>
    /// Adds an FName parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddNameParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out); 
    
    /// <summary>
    /// Adds an FString parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddStringParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out); 
    
    /// <summary>
    /// Adds an FText parameter by-reference to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddTextParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);
    
    /// <summary>
    /// Adds an Array (TArray) containing elements of the property defined in Inner as a parameter to a function.
    /// Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="Inner">Array element type</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddArrayParameter(IUFunction function, string Name, PropertyFuncParam ParamType, IFProperty Inner, out IFProperty? Out);
    
    /// <summary>
    /// Adds a Map (TMap) with it's key and value types defined in Key and Value as a parameter to a function.
    /// Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="Inner">Array element type</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddMapParameter(IUFunction function, string Name, PropertyFuncParam ParamType, IFProperty Key, IFProperty Value, out IFProperty? Out);
    
    /// <summary>
    /// Adds an Enum as a parameter to a function. Intended for inserting parameters to a new blueprint function.
    /// </summary>
    /// <param name="function">The target function</param>
    /// <param name="Name">Name of the parameter</param>
    /// <param name="ParamType">Parameter settings</param>
    /// <returns>True if the parameter was added successfully.</returns>
    public bool AddEnumParameter(IUFunction function, string Name, PropertyFuncParam ParamType, Type CSharpType, out IFProperty? Out);
    
    #endregion 
    /// <summary>
    /// Prevents FObjectInitializer::InitProperties from overwriting the uninitialized value at a field. Used in cases where the
    /// value of a field is initialized before FObjectInitializer::InitProperties is called such as in the class's
    /// C++ constructor (e.g UActorComponent::OwnerPrivate)
    /// </summary>
    public void SkipInitializationForNextProperty();
    
    #region New Struct Construction

    /// <summary>
    /// Get the package object for the engine "/Script/Engine"
    /// </summary>
    /// <returns>The package object for the engine if it's been initialized.</returns>
    public IUObject? GetEnginePackage();
    
    /// <summary>
    /// Get the package object for the game
    /// </summary>
    /// <returns>The package object for the game if it's been initialized.</returns>
    public IUObject? GetGamePackage();

    /// <summary>
    /// Create a Int8 param to insert into a struct param's property list. This is used when registering new
    /// struct types to the engine at runtime.
    /// </summary>
    /// <param name="Name">Param's name.</param>
    /// <param name="Offset">Param's offset.</param>
    [Obsolete("Use AddI8Property instead")]
    public IFGenericPropertyParams? CreateI8Param(string Name, int Offset);
    
    /// <summary>
    /// Create a Int16 param to insert into a struct param's property list. This is used when registering new
    /// struct types to the engine at runtime.
    /// </summary>
    /// <param name="Name">Param's name.</param>
    /// <param name="Offset">Param's offset.</param>
    [Obsolete("Use AddI16Property instead")]
    public IFGenericPropertyParams? CreateI16Param(string Name, int Offset);
    
    /// <summary>
    /// Create a Int32 param to insert into a struct param's property list. This is used when registering new
    /// struct types to the engine at runtime.
    /// </summary>
    /// <param name="Name">Param's name.</param>
    /// <param name="Offset">Param's offset.</param>
    [Obsolete("Use AddI16Property instead")]
    public IFGenericPropertyParams? CreateI32Param(string Name, int Offset);
    
    /// <summary>
    /// Create a Int64 param to insert into a struct param's property list. This is used when registering new
    /// struct types to the engine at runtime.
    /// </summary>
    /// <param name="Name">Param's name.</param>
    /// <param name="Offset">Param's offset.</param>
    [Obsolete("Use AddI16Property instead")]
    public IFGenericPropertyParams? CreateI64Param(string Name, int Offset);
    
    /// <summary>
    /// Create a UInt8 param to insert into a struct param's property list. This is used when registering new
    /// struct types to the engine at runtime.
    /// </summary>
    /// <param name="Name">Param's name.</param>
    /// <param name="Offset">Param's offset.</param>
    [Obsolete("Use AddU8Property instead")]
    public IFGenericPropertyParams? CreateU8Param(string Name, int Offset);
    
    /// <summary>
    /// Create a UInt16 param to insert into a struct param's property list. This is used when registering new
    /// struct types to the engine at runtime.
    /// </summary>
    /// <param name="Name">Param's name.</param>
    /// <param name="Offset">Param's offset.</param>
    [Obsolete("Use AddU16Property instead")]
    public IFGenericPropertyParams? CreateU16Param(string Name, int Offset);
    
    /// <summary>
    /// Create a UInt32 param to insert into a struct param's property list. This is used when registering new
    /// struct types to the engine at runtime.
    /// </summary>
    /// <param name="Name">Param's name.</param>
    /// <param name="Offset">Param's offset.</param>
    [Obsolete("Use AddU32Property instead")]
    public IFGenericPropertyParams? CreateU32Param(string Name, int Offset);
    
    /// <summary>
    /// Create a UInt64 param to insert into a struct param's property list. This is used when registering new
    /// struct types to the engine at runtime.
    /// </summary>
    /// <param name="Name">Param's name.</param>
    /// <param name="Offset">Param's offset.</param>
    [Obsolete("Use AddU64Property instead")]
    public IFGenericPropertyParams? CreateU64Param(string Name, int Offset);
    
    /// <summary>
    /// Create a float param to insert into a struct param's property list. This is used when registering new
    /// struct types to the engine at runtime.
    /// </summary>
    /// <param name="Name">Param's name.</param>
    /// <param name="Offset">Param's offset.</param>
    [Obsolete("Use AddF32Property instead")]
    public IFGenericPropertyParams? CreateF32Param(string Name, int Offset);
    
    /// <summary>
    /// Create a double param to insert into a struct param's property list. This is used when registering new
    /// struct types to the engine at runtime.
    /// </summary>
    /// <param name="Name">Param's name.</param>
    /// <param name="Offset">Param's offset.</param>
    [Obsolete("Use AddF64Property instead")]
    public IFGenericPropertyParams? CreateF64Param(string Name, int Offset);

    /// <summary>
    /// Create a new UE struct definition at runtime which can be used by Blueprints and Object XML. This can be used
    /// to annotate instances of another struct with an inner type.
    /// </summary>
    /// <param name="Name">Name of the new struct.</param>
    /// <param name="Size">Size of the new struct.</param>
    /// <param name="Fields">A list of exposed fields within this struct.</param>
    /// <param name="Out">New script struct.</param>
    /// <returns>True if the struct was created successfully</returns>
    [Obsolete("Use CreateScriptStruct using the PostConstruct callback instead")]
    public bool CreateScriptStruct(string Name, int Size, List<IFPropertyParams> Fields, out IUScriptStruct? Out);

    /// <summary>
    /// Create a new UE struct definition at runtime which can be used by Blueprints and Object XML. This can be used
    /// to annotate instances of another struct with an inner type.
    /// </summary>
    /// <param name="Name">Name of the new struct.</param>
    /// <param name="Size">Size of the new struct.</param>
    /// <param name="PostConstruct">Callback executed if the struct is constructed. Use this to add fields.</param>
    /// <param name="Out">New script struct.</param>
    /// <returns>True if the struct was created successfully</returns>
    public bool CreateScriptStruct(string Name, int Size, Action<IUScriptStruct> PostConstruct, out IUScriptStruct? Out);

    /// <summary>
    /// Create a new UE struct definition at runtime which can be used by Blueprints and Object XML. This can be used
    /// to annotate instances of another struct with an inner type.
    /// </summary>
    /// <param name="Name">Name of the new struct.</param>
    /// <param name="Out">New script struct.</param>
    /// <typeparam name="TStruct">Struct definition to construct</typeparam>
    /// <returns>True if the struct was created successfully</returns>
    public bool CreateScriptStruct<TStruct>(out IUScriptStruct? Out) where TStruct : unmanaged
    {
        var typeName = typeof(TStruct).Name;
        var name = typeName.StartsWith('F') ? typeName[1..] : typeName;
        return CreateScriptStruct<TStruct>(name, out Out);
    } 
    
    /// <summary>
    /// Create a new UE struct definition at runtime which can be used by Blueprints and Object XML. This can be used
    /// to annotate instances of another struct with an inner type.
    /// </summary>
    /// <param name="Name">Name of the new struct.</param>
    /// <param name="Out">New script struct.</param>
    /// <typeparam name="TStruct">Struct definition to construct</typeparam>
    /// <returns>True if the struct was created successfully</returns>
    public bool CreateScriptStruct<TStruct>(string Name, out IUScriptStruct? Out) where TStruct : unmanaged;
    
    #endregion
    
    #region New Class Construction
    
    /// <summary>
    /// Create a new UE class definition at runtime which can be used by Blueprints. This can be used to reimplement
    /// the structure and methods for a C++ UObject in your Unreal project that is not in the game.
    /// </summary>
    /// <param name="Package">Package path.</param>
    /// <param name="Name">Name of the new class.</param>
    /// <param name="ExtraSize">Number of bytes to extend the class by relative to it's super class.</param>
    /// <param name="ObjectConstructor">Constructor used to initialize a class instance.
    /// Equivalent to InternalConstructor for C++ Unreal classes.</param>
    /// <param name="ClassConstructor">Callback used to initialize the class itself. If you want to include
    /// fields that are exposed to Blueprints/Object XML, use AddProperty in the callback.</param>
    /// <param name="SuperClass">The class that this inherits from.</param>
    /// <param name="WithinClass">The (super)type that the owner object must have to maintain an instance of this class.</param>
    /// <param name="Out">New class.</param>
    /// <returns>True if the class was created successfully</returns>
    public bool CreateClass(string? Package, string Name, int ExtraSize, Action<nint> ObjectConstructor,
        Action<IUClass> ClassConstructor, IUClass SuperClass, IUClass WithinClass, out IUClass? Out);
    
    /// <summary>
    /// Create a new UE class definition at runtime which can be used by Blueprints. This can be used to reimplement
    /// the structure and methods for a C++ UObject in your Unreal project that is not in the game.
    /// </summary>
    /// <param name="Package">Package path.</param>
    /// <param name="Name">Name of the new class.</param>
    /// <param name="ObjectConstructor">Constructor used to initialize a class instance.
    /// Equivalent to InternalConstructor for C++ Unreal classes.</param>
    /// <param name="ClassConstructor">Callback used to initialize the class itself. If you want to include
    /// <param name="SuperClass">The class that this inherits from.</param>
    /// <param name="WithinClass">The (super)type that the owner object must have to maintain an instance of this class.</param>
    /// <param name="Out">New class.</param>
    /// <typeparam name="TObject">Class definition to construct</typeparam>
    /// <returns>True if the class was created successfully</returns>
    public bool CreateClass<TObject>(string? Package, string Name, Action<nint>? ObjectConstructor, 
        Action<IUClass>? ClassConstructor, IUClass SuperClass, IUClass WithinClass, out IUClass? Out) 
        where TObject : unmanaged;

    /// <summary>
    /// Create a new UE class definition at runtime which can be used by Blueprints. This can be used to reimplement
    /// the structure and methods for a C++ UObject in your Unreal project that is not in the game.
    /// </summary>
    /// <param name="Package">Package path.</param>
    /// <param name="ObjectConstructor">Constructor used to initialize a class instance.
    /// Equivalent to InternalConstructor for C++ Unreal classes.</param>
    /// <param name="ClassConstructor">Callback used to initialize the class itself. If you want to include
    /// <param name="SuperClass">The class that this inherits from.</param>
    /// <param name="WithinClass">The (super)type that the owner object must have to maintain an instance of this class.</param>
    /// <param name="Out">New class.</param>
    /// <typeparam name="TObject">Class definition to construct</typeparam>
    /// <returns>True if the class was created successfully</returns>
    public bool CreateClass<TObject>(string? Package, Action<nint>? ObjectConstructor,
        Action<IUClass>? ClassConstructor, IUClass SuperClass, IUClass WithinClass, out IUClass? Out)
        where TObject : unmanaged
    {
        var typeName = typeof(TObject).Name;
        var name = typeName.StartsWith('U') || typeName.StartsWith('A') ? typeName[1..] : typeName;
        return CreateClass<TObject>(Package, name, ObjectConstructor, ClassConstructor, SuperClass, WithinClass, out Out);
    }
    
    /// <summary>
    /// Create a new UE class definition at runtime which can be used by Blueprints. This can be used to reimplement
    /// the structure and methods for a C++ UObject in your Unreal project that is not in the game.
    /// </summary>
    /// <param name="Name">Name of the new class.</param>
    /// <param name="ObjectConstructor">Constructor used to initialize a class instance.
    /// Equivalent to InternalConstructor for C++ Unreal classes.</param>
    /// <param name="SuperClass">The class that this inherits from.</param>
    /// <param name="WithinClass">The (super)type that the owner object must have to maintain an instance of this class.</param>
    /// <param name="Out">New class.</param>
    /// <typeparam name="TObject">Class definition to construct</typeparam>
    /// <returns>True if the class was created successfully</returns>
    public bool CreateClass<TObject>(string? Package, string Name, Action<nint>? ObjectConstructor, IUClass SuperClass, 
        IUClass WithinClass, out IUClass? Out) where TObject : unmanaged;

    /// <summary>
    /// Create a new UE class definition at runtime which can be used by Blueprints. This can be used to reimplement
    /// the structure and methods for a C++ UObject in your Unreal project that is not in the game.
    /// </summary>
    /// <param name="ObjectConstructor">Constructor used to initialize a class instance.
    /// Equivalent to InternalConstructor for C++ Unreal classes.</param>
    /// <param name="SuperClass">The class that this inherits from.</param>
    /// <param name="WithinClass">The (super)type that the owner object must have to maintain an instance of this class.</param>
    /// <param name="Out">New class.</param>
    /// <typeparam name="TObject">Class definition to construct</typeparam>
    /// <returns>True if the class was created successfully</returns>
    public bool CreateClass<TObject>(string? Package, Action<nint>? ObjectConstructor, IUClass SuperClass,
        IUClass WithinClass, out IUClass? Out) where TObject : unmanaged
    {
        var typeName = typeof(TObject).Name;
        var name = typeName.StartsWith('U') || typeName.StartsWith('A') ? typeName[1..] : typeName;
        return CreateClass<TObject>(Package, name, ObjectConstructor, SuperClass, WithinClass, out Out);
    }

    /// <summary>
    /// Adds a new blueprint method at runtime to an existing UE class. This can be used to reimplement the methods
    /// for a Blueprint visible function you defined in your Unreal project in C++ and is not in the game.
    /// </summary>
    /// <param name="Name">Name of the new function.</param>
    /// <param name="Delegate">A C# delegate that is called when Blueprints invokes the function</param>
    /// <typeparam name="TObject">The target class.</typeparam>
    /// <returns>True if the method was added</returns>
    public bool AddBlueprintMethod<TObject>(string Name, Delegate Delegate) 
        => AddBlueprintMethod(typeof(TObject).Name, Name, Delegate);
    
    /// <summary>
    /// Adds a new blueprint method at runtime to an existing UE class. This can be used to reimplement the methods
    /// for a Blueprint visible function you defined in your Unreal project in C++ and is not in the game.
    /// </summary>
    /// <param name="Class">Name of the target class.</param>
    /// <param name="Name">Name of the new function.</param>
    /// <param name="Delegate">A C# delegate that is called when Blueprints invokes the function</param>
    /// <returns>True if the method was added</returns>
    public bool AddBlueprintMethod(string Class, string Name, Delegate Delegate);
    
    /// <summary>
    /// Adds a new blueprint method at runtime to an existing UE class. This can be used to reimplement the methods
    /// for a Blueprint visible function you defined in your Unreal project in C++ and is not in the game.
    /// </summary>
    /// <param name="Delegate">A C# delegate that is called when Blueprints invokes the function</param>
    /// <typeparam name="TObject">The target class.</typeparam>
    /// <returns>True if the method was added</returns>
    public bool AddBlueprintMethod<TObject>(Delegate Delegate) 
        => AddBlueprintMethod(typeof(TObject).Name, Delegate.Method.Name, Delegate);
    
    /// <summary>
    /// Adds a new blueprint method at runtime to an existing UE class. This can be used to reimplement the methods
    /// for a Blueprint visible function you defined in your Unreal project in C++ and is not in the game.
    /// </summary>
    /// <param name="Class">Name of the target class.
    /// Use this to set the function's parameters and return value for the type reflection system.</param>
    /// <param name="Delegate">A C# delegate that is called when Blueprints invokes the function</param>
    /// <returns>True if the method was added</returns>
    public bool AddBlueprintMethod(string Class, Delegate Delegate)
        => AddBlueprintMethod(Class, Delegate.Method.Name, Delegate);

    /// <summary>
    /// Registers the blueprint methods so that when a blueprint is deserializing, it knows where to look to find a
    /// function added through toolkit.
    /// </summary>
    public void RegisterBlueprintMethods();

    #endregion

    /// <summary>
    /// Get the UPackage name for user-defined UObject types (e.g /Script/Xrd777)
    /// </summary>
    /// <returns>The UPackage name</returns>
    public string? GetPackageNameToUObjectKey();

    /// <summary>
    /// Create a new UE package.
    /// </summary>
    /// <param name="Name">Name of the package</param>
    /// <param name="Out">New package</param>
    /// <returns>True if the package was crated successfully</returns>
    public bool CreatePackage(string Name, out IUPackage? Package);
}