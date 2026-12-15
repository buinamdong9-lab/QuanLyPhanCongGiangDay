SET NOCOUNT ON;

-- 1. Tham so cua Functions va Procedures nghiep vu
SELECT 
    o.type AS ObjType,
    o.name AS ObjectName,
    p.parameter_id,
    p.name AS ParamName,
    ty.name AS DataType,
    CASE WHEN ty.name IN ('nvarchar','nchar') AND p.max_length <> -1 THEN p.max_length / 2 ELSE p.max_length END AS DisplayLength,
    p.is_output,
    p.has_default_value,
    p.default_value
FROM sys.objects o
LEFT JOIN sys.parameters p ON o.object_id = p.object_id
LEFT JOIN sys.types ty ON p.user_type_id = ty.user_type_id
WHERE o.type IN ('FN','IF','TF','P')
  AND o.name NOT LIKE 'sp_%diagram%'
  AND o.name <> 'fn_diagramobjects'
ORDER BY o.type, o.name, p.parameter_id;

-- 2. Trigger events
SELECT 
    t.name AS TriggerName,
    OBJECT_NAME(t.parent_id) AS TableName,
    t.is_disabled,
    t.is_instead_of_trigger,
    STRING_AGG(te.type_desc, ', ') AS Events
FROM sys.triggers t
JOIN sys.trigger_events te ON t.object_id = te.object_id
GROUP BY t.name, t.parent_id, t.is_disabled, t.is_instead_of_trigger
ORDER BY t.name;

-- 3. SQL expression dependencies
SELECT 
    OBJECT_NAME(d.referencing_id) AS ReferencingObject,
    o1.type AS ReferencingType,
    ISNULL(d.referenced_entity_name, '') AS ReferencedObject,
    ISNULL(o2.type, '') AS ReferencedType
FROM sys.sql_expression_dependencies d
JOIN sys.objects o1 ON d.referencing_id = o1.object_id
LEFT JOIN sys.objects o2 ON d.referenced_id = o2.object_id
WHERE o1.name NOT LIKE 'sp_%diagram%'
  AND o1.name <> 'fn_diagramobjects'
ORDER BY o1.type, o1.name, d.referenced_entity_name;
