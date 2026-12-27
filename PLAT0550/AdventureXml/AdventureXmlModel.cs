using System.Xml.Serialization;

namespace Platt0550.AdventureXml;

public abstract class AdventureElement
{
}

public abstract class ActionStep : AdventureElement
{
}

[XmlRoot("adventure")]
public sealed class Adventure : AdventureElement
{
    [XmlAttribute("source")]
    public string Source { get; set; } = string.Empty;

    [XmlAttribute("format")]
    public string Format { get; set; } = string.Empty;

    [XmlElement("prologue", Order = 0)]
    public Prologue Prologue { get; set; } = new();

    [XmlElement("nullWords", Order = 1)]
    public NullWordsSection NullWords { get; set; } = new();

    [XmlElement("synonyms", Order = 2)]
    public SynonymsSection Synonyms { get; set; } = new();

    [XmlElement("places", Order = 3)]
    public PlacesSection Places { get; set; } = new();

    [XmlElement("objects", Order = 4)]
    public ObjectsSection Objects { get; set; } = new();

    [XmlElement("verbs", Order = 5)]
    public VerbsSection Verbs { get; set; } = new();

    [XmlElement("variables", Order = 6)]
    public VariablesSection Variables { get; set; } = new();

    [XmlElement("texts", Order = 7)]
    public TextsSection Texts { get; set; } = new();

    [XmlElement("actions", Order = 8)]
    public ActionSequence Actions { get; set; } = new();

    [XmlElement("initial", Order = 9)]
    public InitialSection Initial { get; set; } = new();

    [XmlElement("labels", Order = 10)]
    public LabelsSection Labels { get; set; } = new();

    [XmlElement("repeat", Order = 11)]
    public RepeatSection Repeat { get; set; } = new();

    [XmlElement("at", Order = 12)]
    public AtElement At { get; set; } = new();

    [XmlElement("define", Order = 13)]
    public List<DefineElement> Defines { get; set; } = new();

    [XmlElement("sourceComposition", Order = 14)]
    public SourceComposition SourceComposition { get; set; } = new();

    [XmlElement("statistics", Order = 15)]
    public Statistics Statistics { get; set; } = new();
}

public sealed class Prologue : AdventureElement
{
    [XmlElement("line")]
    public List<LineElement> Lines { get; set; } = new();
}

public sealed class NullWordsSection : AdventureElement
{
    [XmlText]
    public string? Count { get; set; }

    [XmlElement("entry")]
    public List<EntryElement> Entries { get; set; } = new();
}

public sealed class SynonymsSection : AdventureElement
{
    [XmlText]
    public string? Count { get; set; }

    [XmlElement("entry")]
    public List<EntryElement> Entries { get; set; } = new();
}

public sealed class PlacesSection : AdventureElement
{
    [XmlText]
    public string? Count { get; set; }

    [XmlElement("place")]
    public List<PlaceDefinition> Items { get; set; } = new();
}

public sealed class ObjectsSection : AdventureElement
{
    [XmlText]
    public string? Count { get; set; }

    [XmlElement("object")]
    public List<ObjectDefinition> Items { get; set; } = new();
}

public sealed class VerbsSection : AdventureElement
{
    [XmlText]
    public string? Count { get; set; }

    [XmlElement("verb")]
    public List<VerbDefinition> Items { get; set; } = new();
}

public sealed class VariablesSection : AdventureElement
{
    [XmlText]
    public string? Count { get; set; }

    [XmlElement("variable")]
    public List<VariableDefinition> Items { get; set; } = new();
}

public sealed class TextsSection : AdventureElement
{
    [XmlText]
    public string? Count { get; set; }

    [XmlElement("text")]
    public List<TextDefinition> Items { get; set; } = new();
}

public sealed class InitialSection : AdventureElement
{
    [XmlText]
    public string? Count { get; set; }

    [XmlElement("block")]
    public List<BlockDefinition> Blocks { get; set; } = new();
}

public sealed class LabelsSection : AdventureElement
{
    [XmlText]
    public string? Count { get; set; }

    [XmlElement("label")]
    public List<LabelDefinition> Items { get; set; } = new();
}

public sealed class RepeatSection : AdventureElement
{
    [XmlText]
    public string? Count { get; set; }

    [XmlElement("block")]
    public List<BlockDefinition> Blocks { get; set; } = new();
}

public sealed class PlaceDefinition : AdventureElement
{
    [XmlAttribute("name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement("brief", Order = 0)]
    public BriefElement? Brief { get; set; }

    [XmlElement("description", Order = 1)]
    public DescriptionElement Description { get; set; } = new();
}

public sealed class BriefElement : AdventureElement
{
    [XmlText]
    public string? Text { get; set; }
}

public sealed class DescriptionElement : AdventureElement
{
    [XmlElement("line")]
    public List<LineElement> Lines { get; set; } = new();
}

public sealed class ObjectDefinition : AdventureElement
{
    [XmlAttribute("name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement("state")]
    public List<StateElement> States { get; set; } = new();
}

public sealed class StateElement : AdventureElement
{
    [XmlAttribute("index")]
    public string Index { get; set; } = string.Empty;

    [XmlText]
    public string? Text { get; set; }
}

public sealed class VerbDefinition : AdventureElement
{
    [XmlAttribute("name")]
    public string Name { get; set; } = string.Empty;
}

public sealed class VariableDefinition : AdventureElement
{
    [XmlAttribute("name")]
    public string Name { get; set; } = string.Empty;
}

public sealed class TextDefinition : AdventureElement
{
    [XmlAttribute("name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement("line")]
    public List<LineElement> Lines { get; set; } = new();
}

public sealed class LineElement : AdventureElement
{
    [XmlAttribute("number")]
    public string? Number { get; set; }

    [XmlText]
    public string? Text { get; set; }
}

public sealed class EntryElement : AdventureElement
{
    [XmlAttribute("bitOrValue")]
    public string? BitOrValue { get; set; }

    [XmlAttribute("extra")]
    public string? Extra { get; set; }

    [XmlElement("name", Order = 0)]
    public List<NameElement> Names { get; set; } = new();

    [XmlElement("comment", Order = 1)]
    public CommentElement? Comment { get; set; }
}

public sealed class NameElement : ActionStep
{
    [XmlAttribute("text-key")]
    public string? TextKey { get; set; }

    [XmlAttribute("value")]
    public string? Value { get; set; }

    [XmlText]
    public string? Text { get; set; }
}

public sealed class CommentElement : ActionStep
{
    [XmlText]
    public string? Text { get; set; }
}

public sealed class DefineElement : AdventureElement
{
    [XmlAttribute("name")]
    public string? Name { get; set; }

    [XmlText]
    public string? Text { get; set; }
}

public sealed class SourceComposition : AdventureElement
{
    [XmlElement("define", Order = 0)]
    public DefineElement Define { get; set; } = new();

    [XmlElement("include", Order = 1)]
    public TextValue Include { get; set; } = new();

    [XmlElement("list", Order = 2)]
    public TextValue List { get; set; } = new();

    [XmlElement("nolist", Order = 3)]
    public TextValue NoList { get; set; } = new();

    [XmlElement("xref", Order = 4)]
    public TextValue Xref { get; set; } = new();
}

public sealed class Statistics : AdventureElement
{
    [XmlElement("nullWords", Order = 0)]
    public NullWordsSection NullWords { get; set; } = new();

    [XmlElement("synonyms", Order = 1)]
    public SynonymsSection Synonyms { get; set; } = new();

    [XmlElement("places", Order = 2)]
    public PlacesSection Places { get; set; } = new();

    [XmlElement("objects", Order = 3)]
    public ObjectsSection Objects { get; set; } = new();

    [XmlElement("verbs", Order = 4)]
    public VerbsSection Verbs { get; set; } = new();

    [XmlElement("variables", Order = 5)]
    public VariablesSection Variables { get; set; } = new();

    [XmlElement("texts", Order = 6)]
    public TextsSection Texts { get; set; } = new();

    [XmlElement("actions", Order = 7)]
    public ActionSequence Actions { get; set; } = new();

    [XmlElement("initial", Order = 8)]
    public InitialSection Initial { get; set; } = new();

    [XmlElement("labels", Order = 9)]
    public LabelsSection Labels { get; set; } = new();

    [XmlElement("repeat", Order = 10)]
    public RepeatSection Repeat { get; set; } = new();

    [XmlElement("at", Order = 11)]
    public AtElement At { get; set; } = new();

    [XmlElement("define", Order = 12)]
    public DefineElement Define { get; set; } = new();

    [XmlElement("include", Order = 13)]
    public TextValue Include { get; set; } = new();

    [XmlElement("list", Order = 14)]
    public TextValue List { get; set; } = new();

    [XmlElement("nolist", Order = 15)]
    public TextValue NoList { get; set; } = new();

    [XmlElement("xref", Order = 16)]
    public TextValue Xref { get; set; } = new();
}

public sealed class TextValue : AdventureElement
{
    [XmlText]
    public string? Text { get; set; }
}

public sealed class BlockDefinition : AdventureElement
{
    [XmlAttribute("name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement("actions")]
    public ActionSequence Actions { get; set; } = new();
}

public sealed class LabelDefinition : AdventureElement
{
    [XmlAttribute("name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement("actions")]
    public ActionSequence Actions { get; set; } = new();
}

public sealed class ActionAtPlaceElement : AdventureElement
{
    [XmlAttribute("place")]
    public string Place { get; set; } = string.Empty;

    [XmlElement("comment", typeof(CommentElement))]
    [XmlElement("actions", typeof(ActionSequence))]
    public List<AdventureElement> Children { get; set; } = new();
}

public class ActionSequence : ActionStep
{
    [XmlText]
    public string? StatisticsCount { get; set; }

    [XmlElement("action", typeof(ActionDefinition))]
    [XmlElement("add", typeof(AddAction))]
    [XmlElement("any-of", typeof(AnyOfAction))]
    [XmlElement("apport", typeof(ApportAction))]
    [XmlElement("at", typeof(AtElement))]
    [XmlElement("bic", typeof(BicAction))]
    [XmlElement("bis", typeof(BisAction))]
    [XmlElement("bit", typeof(BitAction))]
    [XmlElement("call", typeof(CallAction))]
    [XmlElement("chance", typeof(ChanceAction))]
    [XmlElement("comment", typeof(CommentElement))]
    [XmlElement("default-object", typeof(DefaultObjectAction))]
    [XmlElement("deposit", typeof(DepositAction))]
    [XmlElement("divide", typeof(DivideAction))]
    [XmlElement("drop", typeof(DropAction))]
    [XmlElement("else", typeof(ElseBranch))]
    [XmlElement("evaluate", typeof(EvaluateAction))]
    [XmlElement("execute", typeof(ExecuteAction))]
    [XmlElement("fin", typeof(FinAction))]
    [XmlElement("for-each-object", typeof(ForEachObjectAction))]
    [XmlElement("for-each-place", typeof(ForEachPlaceAction))]
    [XmlElement("get", typeof(GetAction))]
    [XmlElement("go-to-place", typeof(GoToPlaceAction))]
    [XmlElement("have", typeof(HaveAction))]
    [XmlElement("if", typeof(IfAction))]
    [XmlElement("if-at", typeof(IfAtAction))]
    [XmlElement("if-eq", typeof(IfEqAction))]
    [XmlElement("if-gt", typeof(IfGtAction))]
    [XmlElement("if-have", typeof(IfHaveAction))]
    [XmlElement("if-key", typeof(IfKeyAction))]
    [XmlElement("if-lt", typeof(IfLtAction))]
    [XmlElement("if-near", typeof(IfNearAction))]
    [XmlElement("if-object-at", typeof(IfObjectAtAction))]
    [XmlElement("input", typeof(InputAction))]
    [XmlElement("keyword", typeof(KeywordAction))]
    [XmlElement("lda", typeof(LdaAction))]
    [XmlElement("locate", typeof(LocateAction))]
    [XmlElement("move", typeof(MoveAction))]
    [XmlElement("multiply", typeof(MultiplyAction))]
    [XmlElement("name", typeof(NameElement))]
    [XmlElement("near", typeof(NearAction))]
    [XmlElement("next-record", typeof(NextRecordAction))]
    [XmlElement("query", typeof(QueryAction))]
    [XmlElement("random", typeof(RandomAction))]
    [XmlElement("reset-condition-skip", typeof(ResetConditionSkipAction))]
    [XmlElement("return", typeof(ReturnAction))]
    [XmlElement("say", typeof(SayAction))]
    [XmlElement("say-value", typeof(SayValueAction))]
    [XmlElement("set", typeof(SetAction))]
    [XmlElement("smove", typeof(SMoveAction))]
    [XmlElement("stop-program", typeof(StopProgramAction))]
    [XmlElement("sub", typeof(SubAction))]
    [XmlElement("system-variable", typeof(SystemVariableAction))]
    public List<ActionStep> Steps { get; set; } = new();
}

public sealed class ThenBranch : ActionSequence
{
}

public sealed class ElseBranch : ActionSequence
{
}

public sealed class BodySequence : ActionSequence
{
}

public sealed class ActionDefinition : ActionStep
{
    [XmlAttribute("verb")]
    public string Verb { get; set; } = string.Empty;

    [XmlAttribute("object")]
    public string? Object { get; set; }

    [XmlElement("comment", typeof(CommentElement))]
    [XmlElement("actions", typeof(ActionSequence))]
    public List<AdventureElement> Children { get; set; } = new();
}

public sealed class AtElement : ActionStep
{
    [XmlAttribute("places")]
    public string? Places { get; set; }

    [XmlText]
    public string? StatisticsCount { get; set; }

    [XmlElement("actionAtPlace", typeof(ActionAtPlaceElement))]
    [XmlElement("comment", typeof(CommentElement))]
    [XmlElement("then", typeof(ThenBranch))]
    public List<AdventureElement> Children { get; set; } = new();
}

public abstract class CommentedAction : ActionStep
{
    [XmlElement("comment")]
    public List<CommentElement> Comments { get; set; } = new();
}

public abstract class BranchingAction : ActionStep
{
    [XmlElement("comment", typeof(CommentElement))]
    [XmlElement("then", typeof(ThenBranch))]
    [XmlElement("else", typeof(ElseBranch))]
    public List<AdventureElement> Children { get; set; } = new();
}

public abstract class IteratorAction : ActionStep
{
    [XmlElement("comment", typeof(CommentElement))]
    [XmlElement("body", typeof(BodySequence))]
    public List<AdventureElement> Children { get; set; } = new();
}

public sealed class IfAction : ActionStep
{
    [XmlElement("condition", typeof(ConditionElement))]
    [XmlElement("then", typeof(ThenBranch))]
    [XmlElement("else", typeof(ElseBranch))]
    [XmlElement("comment", typeof(CommentElement))]
    public List<AdventureElement> Children { get; set; } = new();
}

public sealed class ConditionElement : AdventureElement
{
    [XmlElement("if-at", typeof(IfAtAction))]
    [XmlElement("if-eq", typeof(IfEqAction))]
    [XmlElement("if-gt", typeof(IfGtAction))]
    [XmlElement("if-have", typeof(IfHaveAction))]
    [XmlElement("if-key", typeof(IfKeyAction))]
    [XmlElement("if-lt", typeof(IfLtAction))]
    [XmlElement("if-near", typeof(IfNearAction))]
    [XmlElement("if-object-at", typeof(IfObjectAtAction))]
    [XmlElement("bit", typeof(BitAction))]
    [XmlElement("chance", typeof(ChanceAction))]
    [XmlElement("and", typeof(AndAction))]
    [XmlElement("or", typeof(OrAction))]
    [XmlElement("not", typeof(NotAction))]
    [XmlElement("eor", typeof(EorAction))]
    public List<ActionStep> Terms { get; set; } = new();
}

public sealed class AddAction : CommentedAction
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("value")] public string Value { get; set; } = string.Empty;
}

public sealed class AnyOfAction : BranchingAction
{
    [XmlAttribute("words")] public string Words { get; set; } = string.Empty;
}

public sealed class ApportAction : CommentedAction
{
    [XmlAttribute("object")] public string Object { get; set; } = string.Empty;
    [XmlAttribute("destination")] public string Destination { get; set; } = string.Empty;
}

public sealed class BicAction : CommentedAction
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("mask")] public string Mask { get; set; } = string.Empty;
}

public sealed class BisAction : CommentedAction
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("mask")] public string Mask { get; set; } = string.Empty;
}

public sealed class BitAction : BranchingAction
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("mask")] public string Mask { get; set; } = string.Empty;
}

public sealed class CallAction : CommentedAction
{
    [XmlAttribute("label")] public string Label { get; set; } = string.Empty;
}

public sealed class ChanceAction : BranchingAction
{
    [XmlAttribute("percent")] public string Percent { get; set; } = string.Empty;
}

public sealed class DefaultObjectAction : CommentedAction
{
    [XmlAttribute("object-mask")] public string ObjectMask { get; set; } = string.Empty;
}

public sealed class DepositAction : ActionStep
{
    [XmlAttribute("object")] public string Object { get; set; } = string.Empty;
    [XmlAttribute("value")] public string Value { get; set; } = string.Empty;
}

public sealed class DivideAction : CommentedAction
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("value")] public string Value { get; set; } = string.Empty;
}

public sealed class DropAction : ActionStep
{
    [XmlAttribute("object")] public string Object { get; set; } = string.Empty;
}

public sealed class EvaluateAction : ActionStep
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("source")] public string Source { get; set; } = string.Empty;
}

public sealed class ExecuteAction : CommentedAction
{
    [XmlAttribute("operation")] public string Operation { get; set; } = string.Empty;
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("source-opcode")] public string SourceOpcode { get; set; } = string.Empty;
}

public sealed class FinAction : ActionStep
{
    [XmlAttribute("unreachable")] public string Unreachable { get; set; } = string.Empty;
}

public sealed class ForEachObjectAction : IteratorAction
{
    [XmlAttribute("variable")] public string Variable { get; set; } = string.Empty;
    [XmlAttribute("source-opcode")] public string SourceOpcode { get; set; } = string.Empty;
}

public sealed class ForEachPlaceAction : IteratorAction
{
    [XmlAttribute("variable")] public string Variable { get; set; } = string.Empty;
    [XmlAttribute("source-opcode")] public string SourceOpcode { get; set; } = string.Empty;
}

public sealed class GetAction : CommentedAction
{
    [XmlAttribute("object")] public string Object { get; set; } = string.Empty;
}

public sealed class GoToPlaceAction : CommentedAction
{
    [XmlAttribute("destination")] public string Destination { get; set; } = string.Empty;
}

public sealed class HaveAction : BranchingAction
{
    [XmlAttribute("object")] public string Object { get; set; } = string.Empty;
}

public sealed class IfAtAction : BranchingAction
{
    [XmlAttribute("place")] public string Place { get; set; } = string.Empty;
}

public sealed class IfEqAction : BranchingAction
{
    [XmlAttribute("left")] public string Left { get; set; } = string.Empty;
    [XmlAttribute("right")] public string Right { get; set; } = string.Empty;
}

public sealed class IfGtAction : BranchingAction
{
    [XmlAttribute("left")] public string Left { get; set; } = string.Empty;
    [XmlAttribute("right")] public string Right { get; set; } = string.Empty;
}

public sealed class IfHaveAction : BranchingAction
{
    [XmlAttribute("object")] public string Object { get; set; } = string.Empty;
}

public sealed class IfKeyAction : BranchingAction
{
    [XmlAttribute("word")] public string Word { get; set; } = string.Empty;
}

public sealed class IfLtAction : BranchingAction
{
    [XmlAttribute("left")] public string Left { get; set; } = string.Empty;
    [XmlAttribute("right")] public string Right { get; set; } = string.Empty;
}

public sealed class IfNearAction : BranchingAction
{
    [XmlAttribute("object")] public string Object { get; set; } = string.Empty;
}

public sealed class IfObjectAtAction : BranchingAction
{
    [XmlAttribute("object")] public string Object { get; set; } = string.Empty;
    [XmlAttribute("place")] public string Place { get; set; } = string.Empty;
}

public sealed class InputAction : ActionStep
{
}

public sealed class KeywordAction : BranchingAction
{
    [XmlAttribute("words")] public string Words { get; set; } = string.Empty;
}

public sealed class LdaAction : CommentedAction
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("raw-value")] public string RawValue { get; set; } = string.Empty;
}

public sealed class LocateAction : ActionStep
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("object")] public string Object { get; set; } = string.Empty;
}

public sealed class MoveAction : CommentedAction
{
    [XmlAttribute("verb")] public string Verb { get; set; } = string.Empty;
    [XmlAttribute("destination")] public string Destination { get; set; } = string.Empty;
}

public sealed class MultiplyAction : CommentedAction
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("value")] public string Value { get; set; } = string.Empty;
    [XmlAttribute("source-opcode")] public string SourceOpcode { get; set; } = string.Empty;
}

public sealed class NearAction : BranchingAction
{
    [XmlAttribute("object")] public string Object { get; set; } = string.Empty;
}

public sealed class NextRecordAction : CommentedAction
{
}

public sealed class QueryAction : BranchingAction
{
    [XmlAttribute("prompt")] public string Prompt { get; set; } = string.Empty;
}

public sealed class RandomAction : CommentedAction
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("maximum")] public string Maximum { get; set; } = string.Empty;
}

public sealed class ResetConditionSkipAction : ActionStep
{
}

public sealed class ReturnAction : ActionStep
{
}

public sealed class SayAction : CommentedAction
{
    [XmlAttribute("key")] public string Key { get; set; } = string.Empty;
}

public sealed class SayValueAction : CommentedAction
{
    [XmlAttribute("text-key")] public string TextKey { get; set; } = string.Empty;
    [XmlAttribute("value")] public string Value { get; set; } = string.Empty;
}

public sealed class SetAction : CommentedAction
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("value")] public string Value { get; set; } = string.Empty;
}

public sealed class SMoveAction : ActionStep
{
    [XmlAttribute("verb")] public string Verb { get; set; } = string.Empty;
    [XmlAttribute("destination")] public string Destination { get; set; } = string.Empty;
    [XmlAttribute("message")] public string Message { get; set; } = string.Empty;
}

public sealed class StopProgramAction : CommentedAction
{
}

public sealed class SubAction : CommentedAction
{
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("value")] public string Value { get; set; } = string.Empty;
}

public sealed class SystemVariableAction : CommentedAction
{
    [XmlAttribute("key")] public string Key { get; set; } = string.Empty;
    [XmlAttribute("target")] public string Target { get; set; } = string.Empty;
    [XmlAttribute("source-opcode")] public string SourceOpcode { get; set; } = string.Empty;
}

public sealed class AndAction : CommentedAction
{
}

public sealed class OrAction : ActionStep
{
}

public sealed class NotAction : ActionStep
{
}

public sealed class EorAction : ActionStep
{
}
