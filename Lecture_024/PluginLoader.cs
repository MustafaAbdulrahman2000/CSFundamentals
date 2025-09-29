using System.Reflection;

namespace Lecture_024;

public static class PluginLoader
{
    public static List<Type> GetCommandTypes(Assembly assembly)
    {
        var types = assembly.GetTypes();
        var result = new List<Type>();

        foreach (var type in types)
        {
            if (type.IsPublic && !type.IsAbstract && typeof(ICommand).IsAssignableFrom(type))
            {
                result.Add(type);
            }
        }

        return result;
    }

    public static object CreateCommandInstance(Type commandType)
    {
        var command = Activator.CreateInstance(commandType);

        return command as ICommand;
    }

    public static void InvokeExecuteMethod(object commandInstance, Dictionary<string, object> parameters)
    {
        var type = commandInstance.GetType();
        var method = type.GetMethod("Execute");
        object result;
        
        if (method.IsPublic && method.GetParameters().Count() == 1)
        {
            object[] param = new object[] {parameters.ElementAt(0)};
            result = method.Invoke(commandInstance, param);
        }
    }
}
