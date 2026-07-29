using System.Collections.Generic;
using DbcParserLib.Model;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DbcParserLib.Tests")]
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
namespace DbcParserLib
{
    public class Dbc
    {
        public IEnumerable<Node> Nodes {get;}
        public IEnumerable<Message> Messages {get;}
        public IEnumerable<EnvironmentVariable> EnvironmentVariables { get; }
        public IEnumerable<CustomProperty> GlobalProperties { get; }

        public VectorExtensions VectorExtensions { get; }

        public Dbc(IEnumerable<Node> nodes, IEnumerable<Message> messages, IEnumerable<EnvironmentVariable> environmentVariables,
            IEnumerable<CustomProperty> globalProperties, VectorExtensions vectorExtensions = null)
        {
            Nodes = nodes;
            Messages = messages;
            EnvironmentVariables = environmentVariables;
            GlobalProperties = globalProperties;
            //TODO: Null Reference check
            VectorExtensions = vectorExtensions;
        }
    }
}