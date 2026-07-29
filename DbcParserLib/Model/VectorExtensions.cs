using System;
using System.Collections.Generic;
using System.Text;

namespace DbcParserLib.Model
{
    public class VectorExtensions
    {
        public IEnumerable<RelationCustomPropertyDefinition> RelationProperties { get; }

        public IEnumerable<RelationCustomPropertyValue> RelationPropertyValues { get; }


        public VectorExtensions(
            IEnumerable<RelationCustomPropertyDefinition> relationProperties,
            IEnumerable<RelationCustomPropertyValue> relationPropertyValues)
        {
            RelationProperties = relationProperties;
            RelationPropertyValues = relationPropertyValues;
        }
    }

    public enum RelationObjectType
    {
        NodeSignal,
        NodeMessage,
        NodeEnvironment
    }


    public class RelationCustomPropertyValue
    {
        public string PropertyName { get; }

        public RelationObjectType RelationType { get; }

        public string NodeName { get; }

        public uint MessageId { get; }

        public string SignalName { get; }

        public string Value { get; }


        public RelationCustomPropertyValue(
            string propertyName,
            RelationObjectType relationType,
            string nodeName,
            uint messageId,
            string signalName,
            string value)
        {
            PropertyName = propertyName;
            RelationType = relationType;
            NodeName = nodeName;
            MessageId = messageId;
            SignalName = signalName;
            Value = value;
        }
    }

    public class RelationCustomPropertyDefinition
    {
        public RelationObjectType RelationType { get; }

        public CustomPropertyDefinition Property { get; }


        public RelationCustomPropertyDefinition(
            RelationObjectType relationType,
            CustomPropertyDefinition property)
        {
            RelationType = relationType;
            Property = property;
        }
    }
}
