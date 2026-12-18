using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using JetBrains.ReSharper.Psi.Tree;

namespace ReSharperPlugin.ReqnrollRiderPlugin.Psi;

public class GherkinScenarioOutline() : GherkinElement(GherkinNodeTypes.SCENARIO_OUTLINE), IGherkinScenario
{

    public bool IsBackground()
    {
        return FirstChild?.NodeType == GherkinTokenTypes.BACKGROUND_KEYWORD;
    }

    public string GetScenarioText()
    {
        var titleStart = FindFirstTitleNode();
        if (titleStart == null)
            return null;

        var title = new StringBuilder();
        for (var node = titleStart; node != null && node.NodeType != GherkinTokenTypes.NEW_LINE; node = node.NextSibling)
        {
            title.Append(node.GetText());
        }

        var text = title.ToString().Trim();
        return text.Length == 0 ? null : text;
    }

    private ITreeNode FindFirstTitleNode()
    {
        for (var node = FirstChild; node != null; node = node.NextSibling)
        {
            if (node is GherkinStepParameter
                || node.NodeType == GherkinTokenTypes.TEXT
                || node.NodeType == GherkinTokenTypes.STEP_PARAMETER_BRACE)
            {
                return node;
            }
        }

        return null;
    }

    public IEnumerable<GherkinStep> GetSteps()
    {
        return this.Children<GherkinStep>();
    }

    public override string ToString()
    {
        if (IsBackground())
            return "GherkinScenarioOutline(Background):";

        return $"GherkinScenarioOutline: {GetScenarioText()}";
    }

    public GherkinExamplesBlock GetExamplesBlock()
    {
        return this.Children<GherkinExamplesBlock>().FirstOrDefault();
    }

    public IDictionary<string, string> GetExampleData(int exampleIndex)
    {
        return GetExamplesBlock()?.GetExampleData(exampleIndex) ?? ImmutableDictionary<string, string>.Empty;
    }
}