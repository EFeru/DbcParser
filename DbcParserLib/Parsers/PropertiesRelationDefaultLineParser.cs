using DbcParserLib.Model;
using DbcParserLib.Observers;
using System.Text.RegularExpressions;

namespace DbcParserLib.Parsers
{
    internal class PropertiesRelationDefaultLineParser : ILineParser
    {
        private const string AttributeNameGroup = "AttributeName";
        private const string AttributeValueGroup = "AttributeValue";

        private const string PropertiesDefinitionRelationDefaultLineStarter = "BA_DEF_DEF_REL_ ";

        private readonly string m_propertyDefinitionRelationDefaultParsingRegex =
            $@"BA_DEF_DEF_REL_\s+""(?<{AttributeNameGroup}>[a-zA-Z_][\w\-]*)""\s+" +
            $@"(?<{AttributeValueGroup}>-?\d+|[\d\+\-eE.]+|""[^""]*"")\s*;";


        private readonly IParseFailureObserver m_observer;


        public PropertiesRelationDefaultLineParser(IParseFailureObserver observer)
        {
            m_observer = observer;
        }


        public bool TryParse(string line, IDbcBuilder builder, INextLineProvider nextLineProvider)
        {
            var cleanLine = line.Trim(' ');

            if (!cleanLine.StartsWith(PropertiesDefinitionRelationDefaultLineStarter))
                return false;


            var match = Regex.Match(
                cleanLine,
                m_propertyDefinitionRelationDefaultParsingRegex);


            if (!match.Success)
            {
                m_observer.PropertyDefaultSyntaxError();
                return true;
            }


            builder.AddRelationCustomPropertyDefaultValue(
                match.Groups[AttributeNameGroup].Value,
                match.Groups[AttributeValueGroup].Value.Replace(Helpers.DoubleQuotes, ""),
                !match.Groups[AttributeValueGroup].Value.StartsWith("\""));


            return true;
        }
    }
}