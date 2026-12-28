// LAND-12K-HARD-1: rounds every float step in C# source, as the river net's hand casts do.
// Every + - * / % whose result is a float gets (float)( ) round it; a op= b on a float becomes a = (float)(a op (b)); f++ becomes f = (float)(f + 1f).
// On .NET the casts change nothing (it rounds each step anyway). On Mono they force the same rounding, whatever its JIT inlines.
// Calls of UnityEngine helpers that do more than one float step (Mathf.Lerp, v.magnitude, Vector2.Dot ...) are swapped for SM's rounded ones (SM.cs).
// rw <refs: folders and dlls, ; between> <outDir or --check> <source files...> ; files after a lone "--" are compiled with the rest but not rewritten
// --check writes nothing: exit code 0 only if there is nothing left to round
// A source file that starts with "#if !LAND_STRICT" is a plain file with a twin: its rounded copy is written as <name>.Strict.cs, starting "#if LAND_STRICT",
// so the project compiles one or the other. For those --check says whether the twin beside the plain file is up to date.
using System; using System.IO; using System.Linq; using System.Collections.Generic;
using Microsoft.CodeAnalysis; using Microsoft.CodeAnalysis.CSharp; using Microsoft.CodeAnalysis.CSharp.Syntax;
sealed class Rw : CSharpSyntaxRewriter {
  readonly SemanticModel sm; public int casts, compounds, incs; public readonly List<string> warn = new List<string>();
  public Rw(SemanticModel m) { sm = m; }
  static bool IsFloat(ITypeSymbol t) => t != null && t.SpecialType == SpecialType.System_Single;
  static ExpressionSyntax F(ExpressionSyntax e) => SyntaxFactory.CastExpression(SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.FloatKeyword)), SyntaxFactory.ParenthesizedExpression(e.WithoutTrivia()));
  static bool AlreadyCast(SyntaxNode node) => node.Parent is ParenthesizedExpressionSyntax p && p.Parent is CastExpressionSyntax c && c.Type.ToString() == "float";
  // UnityEngine helpers: the ones with more than one float step are swapped for SM's rounded ones; the ones that only pass a value on, or do one step into a field, stay; any other is reported
  static readonly HashSet<string> Safe = new HashSet<string> { "Mathf.Abs", "Mathf.Acos", "Mathf.Asin", "Mathf.Atan2", "Mathf.Atan", "Mathf.CeilToInt", "Mathf.Clamp01", "Mathf.Clamp", "Mathf.Cos", "Mathf.Exp", "Mathf.Floor", "Mathf.Ceil", "Mathf.Round", "Mathf.FloorToInt", "Mathf.Max", "Mathf.Min", "Mathf.Pow", "Mathf.RoundToInt", "Mathf.Sign", "Mathf.Sin", "Mathf.Sqrt", "Mathf.Tan", "Mathf.Log",
    "Vector2..ctor", "Vector3..ctor", "Rect..ctor", "Rect.position", "Rect.xMin", "Rect.yMin", "Rect.x", "Rect.y", "Rect.width", "Rect.height", "Vector2.zero", "Vector2.one", "Vector2.up", "Vector2.right", "Vector3.zero", "Vector3.up", "Vector3.one",
    "Vector2.op_Addition", "Vector2.op_Subtraction", "Vector2.op_Multiply", "Vector2.op_Division", "Vector2.op_UnaryNegation", "Vector3.op_Addition", "Vector3.op_Subtraction", "Vector3.op_Multiply", "Vector3.op_Division", "Vector3.op_UnaryNegation" };
  static readonly Dictionary<string, string> Swap = new Dictionary<string, string> { { "Mathf.Lerp", "Lerp" }, { "Mathf.InverseLerp", "InverseLerp" }, { "Mathf.SmoothStep", "SmoothStep" }, { "Mathf.Repeat", "Repeat" }, { "Vector2.Dot", "Dot" }, { "Vector2.Lerp", "Lerp" },
    { "Vector2.magnitude", "Mag" }, { "Vector2.sqrMagnitude", "Sqr" }, { "Vector2.normalized", "Norm" }, { "Vector3.magnitude", "Mag" }, { "Vector3.normalized", "Norm" }, { "Rect.xMax", "XMax" }, { "Rect.yMax", "YMax" }, { "Rect.Contains", "Contains" }, { "Vector2.Normalize", "Norm" } };
  public int swaps;
  static string Key(ISymbol s) { if (s == null || s.ContainingType == null || s.ContainingType.ContainingNamespace?.ToString() != "UnityEngine") return null; string t = s.ContainingType.Name; if (t != "Mathf" && t != "Vector2" && t != "Vector3" && t != "Rect") return null; if (s is IFieldSymbol) return null; return t + "." + s.Name; }
  static ExpressionSyntax Sm(string name, params ExpressionSyntax[] args) => SyntaxFactory.InvocationExpression(SyntaxFactory.ParseExpression("SM." + name), SyntaxFactory.ArgumentList(SyntaxFactory.SeparatedList(args.Select(x => SyntaxFactory.Argument(x.WithoutTrivia())), Enumerable.Repeat(SyntaxFactory.Token(SyntaxKind.CommaToken).WithTrailingTrivia(SyntaxFactory.Space), Math.Max(0, args.Length - 1)))));
  void Unknown(string k, SyntaxNode n) { if (k != null && !Safe.Contains(k)) warn.Add("NOT ROUNDED (a UnityEngine helper the tool does not know: " + k + ") " + Where(n) + ": " + n); }
  public override SyntaxNode VisitInvocationExpression(InvocationExpressionSyntax node) {
    var sym = sm.GetSymbolInfo(node).Symbol as IMethodSymbol; string k = Key(sym); var n2 = (InvocationExpressionSyntax)base.VisitInvocationExpression(node);
    if (k == null) return n2; if (!Swap.TryGetValue(k, out string to)) { Unknown(k, node); return n2; }
    if (sym.IsStatic) { swaps++; return n2.WithExpression(SyntaxFactory.ParseExpression("SM." + to).WithTriviaFrom(n2.Expression)); }
    var recv = ((MemberAccessExpressionSyntax)n2.Expression).Expression;
    if (k == "Vector2.Normalize") { if (!(node.Parent is ExpressionStatementSyntax) || !Simple(recv)) { warn.Add("NOT ROUNDED (Normalize() inside an expression) " + Where(node) + ": " + node); return n2; } swaps++;
      return SyntaxFactory.AssignmentExpression(SyntaxKind.SimpleAssignmentExpression, recv.WithoutTrivia(), SyntaxFactory.Token(SyntaxKind.EqualsToken).WithLeadingTrivia(SyntaxFactory.Space).WithTrailingTrivia(SyntaxFactory.Space), Sm(to, recv)).WithTriviaFrom(n2); }
    swaps++; return Sm(to, new[] { recv }.Concat(n2.ArgumentList.Arguments.Select(x => x.Expression)).ToArray()).WithTriviaFrom(n2);
  }
  public override SyntaxNode VisitMemberAccessExpression(MemberAccessExpressionSyntax node) {
    bool call = node.Parent is InvocationExpressionSyntax inv && inv.Expression == node; var sym = call ? null : sm.GetSymbolInfo(node).Symbol; string k = sym is IPropertySymbol ? Key(sym) : null;
    var n2 = (MemberAccessExpressionSyntax)base.VisitMemberAccessExpression(node);
    if (k == null) return n2; if (!Swap.TryGetValue(k, out string to)) { Unknown(k, node); return n2; }
    bool written = node.Parent is AssignmentExpressionSyntax asg && asg.Left == node; if (written) return n2;
    swaps++; return Sm(to, n2.Expression).WithTriviaFrom(n2);
  }
  void Op(SyntaxNode node) { var s = sm.GetSymbolInfo(node).Symbol as IMethodSymbol; if (s != null && s.MethodKind == MethodKind.UserDefinedOperator) Unknown(Key(s), node); }
  public override SyntaxNode VisitBinaryExpression(BinaryExpressionSyntax node) { Op(node);
    var k = node.Kind(); bool arith = k == SyntaxKind.AddExpression || k == SyntaxKind.SubtractExpression || k == SyntaxKind.MultiplyExpression || k == SyntaxKind.DivideExpression || k == SyntaxKind.ModuloExpression;
    bool wrap = arith && IsFloat(sm.GetTypeInfo(node).Type) && !sm.GetConstantValue(node).HasValue && !AlreadyCast(node);
    var n2 = (ExpressionSyntax)base.VisitBinaryExpression(node);
    if (!wrap) return n2; casts++; return F(n2).WithTriviaFrom(n2);
  }
  static bool Simple(ExpressionSyntax e) => !e.DescendantNodesAndSelf().Any(n => n is InvocationExpressionSyntax || n is AssignmentExpressionSyntax || n is ObjectCreationExpressionSyntax || n.IsKind(SyntaxKind.PostIncrementExpression) || n.IsKind(SyntaxKind.PreIncrementExpression) || n.IsKind(SyntaxKind.PostDecrementExpression) || n.IsKind(SyntaxKind.PreDecrementExpression));
  string Where(SyntaxNode n) { var p = n.GetLocation().GetLineSpan(); return Path.GetFileName(p.Path) + ":" + (p.StartLinePosition.Line + 1); }
  public override SyntaxNode VisitAssignmentExpression(AssignmentExpressionSyntax node) {
    var k = node.Kind(); SyntaxKind op = k == SyntaxKind.AddAssignmentExpression ? SyntaxKind.AddExpression : k == SyntaxKind.SubtractAssignmentExpression ? SyntaxKind.SubtractExpression : k == SyntaxKind.MultiplyAssignmentExpression ? SyntaxKind.MultiplyExpression : k == SyntaxKind.DivideAssignmentExpression ? SyntaxKind.DivideExpression : k == SyntaxKind.ModuloAssignmentExpression ? SyntaxKind.ModuloExpression : SyntaxKind.None;
    bool fl = op != SyntaxKind.None && IsFloat(sm.GetTypeInfo(node.Left).Type); bool simple = fl && Simple(node.Left);
    if (fl && !simple) warn.Add("NOT ROUNDED (left side is not simple) " + Where(node) + ": " + node);
    var n2 = (AssignmentExpressionSyntax)base.VisitAssignmentExpression(node);
    if (!fl || !simple) return n2; compounds++;
    var sum = SyntaxFactory.BinaryExpression(op, n2.Left.WithoutTrivia(), SyntaxFactory.ParenthesizedExpression(n2.Right.WithoutTrivia()));
    return SyntaxFactory.AssignmentExpression(SyntaxKind.SimpleAssignmentExpression, n2.Left.WithoutTrivia(), SyntaxFactory.Token(SyntaxKind.EqualsToken).WithLeadingTrivia(SyntaxFactory.Space).WithTrailingTrivia(SyntaxFactory.Space), F(sum)).WithTriviaFrom(n2);
  }
  SyntaxNode Inc(ExpressionSyntax node, ExpressionSyntax operand, bool plus, SyntaxNode visited) {
    if (!IsFloat(sm.GetTypeInfo(operand).Type)) return visited;
    bool stmt = node.Parent is ExpressionStatementSyntax || (node.Parent is ForStatementSyntax f && f.Incrementors.Contains(node));
    if (!stmt || !Simple(operand)) { warn.Add("NOT ROUNDED (a float ++ or -- inside an expression) " + Where(node) + ": " + node); return visited; }
    incs++; var one = SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal("1f", 1f));
    var sum = SyntaxFactory.BinaryExpression(plus ? SyntaxKind.AddExpression : SyntaxKind.SubtractExpression, operand.WithoutTrivia(), one);
    return SyntaxFactory.AssignmentExpression(SyntaxKind.SimpleAssignmentExpression, operand.WithoutTrivia(), SyntaxFactory.Token(SyntaxKind.EqualsToken).WithLeadingTrivia(SyntaxFactory.Space).WithTrailingTrivia(SyntaxFactory.Space), F(sum)).WithTriviaFrom(node);
  }
  public override SyntaxNode VisitPostfixUnaryExpression(PostfixUnaryExpressionSyntax node) { bool p = node.IsKind(SyntaxKind.PostIncrementExpression), m = node.IsKind(SyntaxKind.PostDecrementExpression); var v = base.VisitPostfixUnaryExpression(node); return p || m ? Inc(node, node.Operand, p, v) : v; }
  public override SyntaxNode VisitPrefixUnaryExpression(PrefixUnaryExpressionSyntax node) { bool p = node.IsKind(SyntaxKind.PreIncrementExpression), m = node.IsKind(SyntaxKind.PreDecrementExpression); var v = base.VisitPrefixUnaryExpression(node); return p || m ? Inc(node, node.Operand, p, v) : v; }
}
static class Program {
  const string Plain = "#if !LAND_STRICT", Strict = "#if LAND_STRICT";
  static int Main(string[] a) {
    string refs = a[0], outDir = a[1]; var rewrite = new List<string>(); var only = new List<string>(); bool after = false;
    for (int i = 2; i < a.Length; i++) { if (a[i] == "--") { after = true; continue; } (after ? only : rewrite).Add(a[i]); }
    var po = new CSharpParseOptions(LanguageVersion.CSharp9);
    var trees = rewrite.Concat(only).Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), po, f)).ToList();
    var comp = CSharpCompilation.Create("x", trees, refs.Split(';').SelectMany(r => Directory.Exists(r) ? Directory.GetFiles(r, "*.dll") : new[] { r }).Select(f => MetadataReference.CreateFromFile(f)), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));
    var errs = comp.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
    foreach (var e in errs.Take(10)) Console.WriteLine("COMPILE ERROR " + e);
    if (errs.Count > 0) return 1;
    bool check = outDir == "--check"; int stale = 0, twins = 0; if (!check) Directory.CreateDirectory(outDir); int tc = 0, tk = 0, ti = 0, tw = 0, ts = 0;
    for (int i = 0; i < rewrite.Count; i++) {
      var rw = new Rw(comp.GetSemanticModel(trees[i])); var root = rw.Visit(trees[i].GetRoot());
      string text = root.ToFullString(), name = Path.GetFileName(rewrite[i]); bool twin = text.StartsWith(Plain);
      if (twin) { int e = text.IndexOf('\n'); string nl = e > 0 && text[e - 1] == '\r' ? "\r\n" : "\n"; text = Strict + " // LAND-12K-HARD-1: MADE BY tools/land-strict FROM " + name + " - do not edit. Every float step is rounded to float." + nl + text.Substring(e + 1); name = Path.GetFileNameWithoutExtension(name) + ".Strict.cs"; }
      var enc = new System.Text.UTF8Encoding(File.ReadAllBytes(rewrite[i]).Take(3).SequenceEqual(new byte[] { 0xEF, 0xBB, 0xBF }));
      if (!check) File.WriteAllText(Path.Combine(outDir, name), text, enc);
      else if (twin) { string have = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(rewrite[i])), name); bool same = File.Exists(have) && File.ReadAllText(have) == text; Console.WriteLine((same ? "  up to date: " : "  STALE: ") + name); if (!same) stale++; twins++; continue; }
      Console.WriteLine($"{Path.GetFileName(rewrite[i])}: {rw.casts} steps rounded, {rw.compounds} op= rewritten, {rw.incs} ++/-- rewritten, {rw.swaps} helpers swapped, {rw.warn.Count} left"); ts += rw.swaps;
      foreach (var w in rw.warn) Console.WriteLine("  " + w); tc += rw.casts; tk += rw.compounds; ti += rw.incs; tw += rw.warn.Count;
    }
    Console.WriteLine($"all: {tc} steps rounded, {tk} op= rewritten, {ti} ++/-- rewritten, {ts} helpers swapped, {tw} left"); if (check && twins > 0) { Console.WriteLine(stale == 0 && tw == 0 ? $"PASS the {twins} rounded twins are up to date with their plain files" : $"FAIL {stale} rounded twins are stale, {tw} steps left unrounded: run tools/land-strict/mend.sh"); return stale == 0 && tw == 0 ? 0 : 1; }
    if (check) { bool clean = tc + tk + ti + ts + tw == 0; Console.WriteLine(clean ? "PASS every float step in these files is rounded" : "FAIL unrounded float steps: run the tool"); return clean ? 0 : 1; } return tw == 0 ? 0 : 2;
  } }
