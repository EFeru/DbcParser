using DbcParserLib.Model;
using DbcParserLib.Observers;
using System.Text.RegularExpressions;

namespace DbcParserLib.Parsers
{
    internal class PropertiesRelationLineParser : ILineParser
    {
        private const string AttributeNameGroup = "AttributeName";
        private const string RelationTypeGroup = "RelationType";
        private const string NodeNameGroup = "NodeName";
        private const string MessageIdGroup = "MessageId";
        private const string SignalNameGroup = "SignalName";
        private const string ValueGroup = "Value";

        private const string PropertiesRelationLineStarter = "BA_REL_ ";


        private readonly string m_relationRegex =
            $@"BA_REL_\s+""(?<{AttributeNameGroup}>[a-zA-Z_][\w\-]*)""\s+" +
            $@"(?<{RelationTypeGroup}>BU_SG_REL_|BU_BO_REL_|BU_EV_REL_)\s+" +
            $@"(?<{NodeNameGroup}>[a-zA-Z_][\w]*)\s+" +
            $@"(?:SG_\s+(?<{MessageIdGroup}>\d+)\s+(?<{SignalNameGroup}>[a-zA-Z_][\w]*))\s+" +
            $@"(?<{ValueGroup}>-?\d+|[\d\+\-eE.]+|""[^""]*"")\s*;";


        private readonly IParseFailureObserver m_observer;


        public PropertiesRelationLineParser(IParseFailureObserver observer)
        {
            m_observer = observer;
        }


        public bool TryParse(string line, IDbcBuilder builder, INextLineProvider nextLineProvider)
        {
            var cleanLine = line.Trim(' ');

            if (!cleanLine.StartsWith(PropertiesRelationLineStarter))
                return false;


            var match = Regex.Match(cleanLine, m_relationRegex);


            if (!match.Success)
            {
                m_observer.PropertySyntaxError();
                return true;
            }


            builder.AddRelationCustomPropertyValue(
                match.Groups[AttributeNameGroup].Value,
                match.Groups[RelationTypeGroup].Value,
                match.Groups[NodeNameGroup].Value,
                uint.Parse(match.Groups[MessageIdGroup].Value),
                match.Groups[SignalNameGroup].Value,
                match.Groups[ValueGroup].Value);


            return true;
        }
    }
}