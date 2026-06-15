using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Reflection.Metadata;

class Program
{
    static void Main()
    {
        var folder = @"C:\Users\Admin\.nuget\packages\devexpress.expressapp\25.2.7\lib\net8.0";
        var runtimePath = Path.GetDirectoryName(typeof(object).Assembly.Location);
        var resolverPaths = Directory.GetFiles(runtimePath, "*.dll").ToList();
        var devexpressPaths = Directory.GetFiles(@"C:\Users\Admin\.nuget\packages", "DevExpress.*.v25.2.dll", SearchOption.AllDirectories)
            .GroupBy(Path.GetFileNameWithoutExtension, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First());
        resolverPaths.AddRange(devexpressPaths);
        var serviceModelFiles = Directory.GetFiles(@"C:\Users\Admin\.nuget\packages", "System.ServiceModel*.dll", SearchOption.AllDirectories);
        foreach (var serviceModelFile in serviceModelFiles)
        {
            resolverPaths.Add(serviceModelFile);
        }
        resolverPaths = resolverPaths.Distinct(StringComparer.OrdinalIgnoreCase).ToList();

        var resolver = new PathAssemblyResolver(resolverPaths);
        using var mlc = new MetadataLoadContext(resolver);
        var asm = mlc.LoadFromAssemblyPath(Path.Combine(folder, "DevExpress.ExpressApp.v25.2.dll"));
        var types = asm.GetTypes();
        foreach (var type in types)
        {
            var matchingMembers = type.GetMembers()
                .Where(m => m.Name.IndexOf("ShowIn", StringComparison.OrdinalIgnoreCase) >= 0 || m.Name.IndexOf("Visible", StringComparison.OrdinalIgnoreCase) >= 0)
                .ToArray();
            if (matchingMembers.Length == 0)
                continue;
            Console.WriteLine($"\n=== {type.FullName} ===");
            foreach (var member in matchingMembers)
            {
                Console.WriteLine($"{member.MemberType} {member.Name}");
            }
        }
    }
}
