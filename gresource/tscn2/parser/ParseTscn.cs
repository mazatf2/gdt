using System.Diagnostics;
using System.Text;

namespace gdt.gresource.tscn2.parser;

public enum TscnEntryType {
	Empty,
	Header,
	Prop,
}

public enum TscnValueType {
	String,
	Number,
	Boolean,
	Keyword, //true, inf, inf_neg
	Constructor,
	StringName,
	Array,
	Obj,
	NotParsed,
	PropertyKey,
	HeaderKey,
}

public static class Misc {
	public static string RemoveQuotes(string s) {
		var temp = s.Substring(1, s.Length - 2);
		return temp;
	}

	public static string ToCamelCase(string s) {
		var temp = new StringBuilder();
		var isUpper = true;
		for (var i = 0; i < s.Length; i++) {
			if (s[i] == '_') {
				isUpper = true;
				continue;
			}

			if (isUpper) {
				temp.Append(char.ToUpper(s[i]));
				isUpper = false;
				continue;
			}

			temp.Append(s[i]);
		}

		return temp.ToString();
	}
}

public class TscnEntry {
	public required List<TscnEntry> Properties { get; set; } = [];
	public required List<ResultContainer> _Data { get; set; } = [];
	public required TscnEntryType Type { get; set; }
	public string ResType { get; set; } = "";

	public string Path { get; set; } = "";
	public bool IsRoot { get; set; } = false;
	public bool IsTopLevel { get; set; } = false;

	public TscnEntry? Parent { get; set; } = null;
	public List<TscnEntry> Children { get; set; } = [];

	public void _Add(ResultContainer data) => _Data.Add(data);

	public Dictionary<string, ResultContainer> Data {
		get {
			if (field != null) {
				return field;
			}

			field = new Dictionary<string, ResultContainer>();
			for (int i = 0; i < _Data.Count; i += 2) {
				var key = _Data[i];
				var value = _Data[i + 1];
				field.Add(key.value.ToString(), value);
			}

			return field;
		}
		set;
	} = null;

	public IEnumerable<(ResultContainer Key, ResultContainer Value)> GetData() {
		for (var i = 0; i < _Data.Count; i += 2) {
			yield return (_Data[i], _Data[i + 1]);
		}
	}

	public IEnumerable<(ResultContainer Key, ResultContainer Value)> GetProperties() {
		foreach (var tscnEntry in Properties) {
			for (var i = 0; i < tscnEntry._Data.Count; i += 2) {
				yield return (tscnEntry._Data[i], tscnEntry._Data[i + 1]);
			}
		}
	}
}

public ref struct Result {
	public required TscnValueType type;
	public required ReadOnlySpan<char> value;
	public required List<ResultContainer>? raw;
	public required ReadOnlySpan<char> rawValue;

	public ResultContainer ToResultContainer() {
		return new ResultContainer {
			type = type,
			value = value.ToArray(),
			rawValue = rawValue.ToArray(),
			raw = raw,
		};
	}
}

public struct ResultContainer {
	public required TscnValueType type;
	public required ReadOnlyMemory<char> value;
	public required List<ResultContainer>? raw;
	public required ReadOnlyMemory<char> rawValue;

	public Result ToResult() {
		return new Result {
			type = type,
			value = value.Span,
			rawValue = rawValue.Span,
			raw = raw,
		};
	}
}

public class ParseTscn {
	public ReadOnlyMemory<char> input;
	public List<TscnEntry> _result = [];
	private int at = 0;
	private char _ch2 { get => Now(); }
	private TscnEntry? _lastHeader = null;
	public Dictionary<string, TscnEntry> _nodes_by_path = new();

	private TscnEntry _root;

	public TscnEntry? Root { get; set; } = null;
	public List<TscnEntry> Nodes => _nodes_by_path.Values.ToList();

	private TscnEntry AddEmpty() {
		var entry = new TscnEntry {
			Properties = [],
			_Data = [],
			Type = TscnEntryType.Empty,
			ResType = "empty_line",
		};
		_result.Add(entry);
		return entry;
	}

	private TscnEntry AddHeader() {
		var entry = new TscnEntry {
			Properties = [],
			_Data = [],
			Type = TscnEntryType.Header,
		};
		_lastHeader = entry;
		_result.Add(entry);
		return entry;
	}

	private TscnEntry AddProp() {
		var entry = new TscnEntry {
			Properties = [],
			_Data = [],
			Type = TscnEntryType.Prop,
		};
		_lastHeader?.Properties.Add(entry);
		_result.Add(entry);
		return entry;
	}

	Exception Error(string msg) {
		var str = "";
		for (var i = 0; i < at - 1; i++) {
			str += '-';
		}

		str += '^';
		return new Exception($"""
							SyntaxError: {msg} at {at} in '{input}'

							{input}
							{str}
							""");
	}

	private char Now() {
		if (at >= input.Length) {
			Console.WriteLine($"at {at}, input.Length{input.Length}");
			return '\0';
		}

		return input.Span[at];
	}

	private void GoNext() {
		//if (at + 1 <= input.Length-1) {
		at++;
		//}
		//else {
		//	throw Error("No more input data");
		//}
		//if (at > input.Length) {
		//	throw Error("at >= input.Length");
		//}
	}

	private void NowIs_GoNext(char c) {
		if (Now() != c) {
			throw Error($"Expected '{c}' instead of '{Now()}'");
		}

		GoNext();
		//if (c.HasValue && Now() != c.Value) {
		//	throw Error($"Expected '{c}' instead of '{Now()}'");
		//}

		//if (at >= input.Length) {
		//_ch = '\0';
		//return Now();
		//}

		//_ch = input.Span[at];
		//at++;
		//return Now();
	}

	private void SkipWhitespace() {
		while (Now() != '\0' && Now() <= ' ') {
			GoNext();
		}
	}

	private string ReadWhitespace() {
		var value = "";
		while (Now() != '\0' && Now() <= ' ') {
			value += Now();
			GoNext();
		}

		return value;
	}

	public ReadOnlySpan<char> ReadUntil(params char[] chars) {
		var startAt = at;
		for (; at < input.Length; at++) {
			if (chars.Contains(Now())) {
				return input.Span[startAt..at];
			}

			if (Now() == '\0') {
				throw Error("Unexpected end");
			}
		}

		throw Error("Syntax error");
	}

	public void SkipUntil(params char[] chars) {
		while (true) {
			if (chars.Contains(Now())) {
				return;
			}

			if (Now() == '\0') {
				throw Error("Unexpected end");
			}

			GoNext();
		}

		throw Error("Syntax error");
	}

	public Result ParseString() {
		Result res = new Result { type = TscnValueType.String, value = default, raw = null, rawValue = default, };
		if (Now() != '"') {
			return res;
		}

		var startAt = at;
		GoNext();

		for (; at < input.Length; at++) {
			if (Now() == '"') {
				GoNext();
				res.value = input.Span[startAt..at];
				res.rawValue = res.value[1..^1];
				return res;
			}

			if (Now() == '\\') {
				GoNext();
				if (Now() == '"') {
					GoNext();
				}
			}
		}

		throw Error("Syntax error");
	}

	public Result ParseKeyword() {
		Result res = new Result { type = TscnValueType.Keyword, value = default, raw = null, rawValue = default, };
		var startAt = at;
		GoNext();
		for (; at < input.Length; at++) {
			if (char.IsAsciiLetter(Now()) && Now() == '_') {
				continue;
			}

			break;
		}

		res.value = input.Span[startAt..at];
		res.rawValue = res.value;
		return res;
	}

	public Result ParseConstructor() {
		Result cons = new() { type = TscnValueType.Constructor, value = default, rawValue = default, raw = [] };
		var startAt = at;

		SkipUntil('('); //Color()
		GoNext();
		if (Now() == ')') {
			GoNext();
			cons.value = input.Span[startAt..at];
			cons.rawValue = cons.value;
			return cons;
		}

		for (; at < input.Length;) {
			SkipWhitespace();
			if (Now() == ',') {
				GoNext();
				SkipWhitespace();
			}

			if (Now() == ')') {
				GoNext();
				cons.value = input.Span[startAt..at];
				cons.rawValue = cons.value;
				return cons;
			}

			var pv = ParseValue();
			cons.raw.Add(pv.ToResultContainer());
		}

		throw Error("Syntax error");
	}

	public Result ParseArray() {
		var arr = new Result() { type = TscnValueType.Array, value = default, rawValue = default, raw = [], };
		if (Now() != '[') {
			return arr;
		}

		var startAt = at;
		GoNext();

		//[]
		//[ ]
		SkipWhitespace();

		if (Now() == ']') {
			GoNext();
			arr.value = input.Span[startAt..at];
			arr.rawValue = arr.value[1..^1];

			return arr;
		}

		for (; at < input.Length; at++) {
			SkipWhitespace();
			if (Now() == ',') {
				GoNext();
				SkipWhitespace();
			}
			if (Now() == ']') {
				GoNext();
				arr.value = input.Span[startAt..at];
				arr.rawValue = arr.value[1..^1];
				return arr;
			}
			
			var val = ParseValue();
			arr.raw.Add(val.ToResultContainer());
			if (Now() == ']') {
				GoNext();
				arr.value = input.Span[startAt..at];
				arr.rawValue = arr.value[1..^1];
				return arr;
			}
		}

		throw Error("Syntax error");
	}

	public Result ParseObj() {
		var obj = new Result { type = TscnValueType.Obj, value = default, rawValue = default, raw = [], };
		var startAt = at;

		GoNext();
		SkipWhitespace();

		if (Now() == '}') {
			obj.value = input.Span[startAt..at];
			GoNext();
			return obj;
		}

		while (true) {
			var left = ParseValue();
			obj.raw.Add(new() {
				type = left.type,
				value = left.value.ToArray(),
				rawValue = left.rawValue.ToArray(),
				raw = left.raw,
			});

			SkipWhitespace();
			NowIs_GoNext(':');
			SkipWhitespace();

			var right = ParseValue();
			obj.raw.Add(new() {
				type = right.type,
				value = right.value.ToArray(),
				rawValue = right.rawValue.ToArray(),
				raw = right.raw,
			});

			SkipWhitespace();
			if (Now() == ',') {
				NowIs_GoNext(',');
				SkipWhitespace();
			}

			if (Now() == '}') {
				NowIs_GoNext('}');
				obj.value = input.Span[startAt..at];
				obj.rawValue = obj.value;
				return obj;
			}
		}
	}

	public TscnEntry ParseHeader() {
		var header = AddHeader();
		NowIs_GoNext('[');
		var headerName = ReadUntil(']', ' ');
		header.ResType = headerName.ToString();

		if (Now() == ']') {
			GoNext();
			return header;
		}

		while (true) {
			SkipWhitespace();
			var key = ReadUntil(' ', '=', ']');

			if (Now() == ']') {
				NowIs_GoNext(']');
				return header;
			}

			header._Add(new ResultContainer { type = TscnValueType.HeaderKey, value = key.ToArray(), rawValue = default, raw = [] });

			SkipWhitespace();
			NowIs_GoNext('=');
			SkipWhitespace();

			if (Now() == '"') {
				header._Add(ParseString().ToResultContainer());
				continue;
			}

			var value = ReadUntil(']', ' ');
			header._Add(new ResultContainer() { type = TscnValueType.HeaderKey, value = value.ToArray(), rawValue = default, raw = [] });

			if (Now() == ' ') {
				NowIs_GoNext(' ');
			}

			continue;
		}
	}

	public Result ParseNumber() {
		Result num = new() { type = TscnValueType.Number, value = default, raw = null, rawValue = default };
		var startAt = at;
		if (Now() == '-') {
			GoNext();
		}

		if (Now() >= '0' && Now() <= '9') {
			GoNext();
			while (Now() >= '0' && Now() <= '9') {
				GoNext();
			}
		}

		if (Now() == '.') {
			GoNext();
			while (Now() >= '0' && Now() <= '9') {
				GoNext();
			}
		}

		if (Now() == 'e' || Now() == 'E') {
			GoNext();
			if (Now() == '-' || Now() == '+') {
				GoNext();
			}

			while (Now() >= '0' && Now() <= '9') {
				GoNext();
			}
		}

		for (; at < input.Length; at++) {
			if (char.IsDigit(Now())) {
				continue;
			}

			break;
		}

		num.value = input.Span[startAt..at];
		num.rawValue = num.value;
		return num;
	}

	public Result ParseValue() {
		var startAt = at;
		if (Now() == '"') {
			var valueStr = ParseString();
			return valueStr;
		}

		if (Now() == '&') {
			GoNext();
			var valueStr = ParseString();
			valueStr.type = TscnValueType.StringName;
			valueStr.value = input.Span[startAt..at];
			valueStr.rawValue = valueStr.value[2..^1];
			return valueStr;
		}

		if (Now() == '[') {
			return ParseArray();
		}

		if (Now() == '{') {
			return ParseObj();
		}

		if (Now() == '-') {
			return ParseNumber();
		}

		if (Now() >= '0' && Now() <= '9') {
			return ParseNumber();
		}

		SkipUntil('\n', '\0', ':', '(');
		if (Now() == '(') {
			var cons = ParseConstructor();
			cons.value = input.Span[startAt..at];
			cons.rawValue = cons.value;
			return cons;
		}

		return new Result {
			type = TscnValueType.NotParsed,
			value = input.Span[startAt..at],
			rawValue = input.Span[startAt..at],
			raw = null,
		};
	}

	public TscnEntry ParseProp() {
		var prop = AddProp();

		var propKey = ReadUntil('=', ' ');
		prop._Add(new ResultContainer { type = TscnValueType.PropertyKey, value = propKey.ToArray(), rawValue = default, raw = [] });

		SkipWhitespace();
		NowIs_GoNext('=');
		SkipWhitespace();

		var value = ParseValue();
		prop._Add(value.ToResultContainer());

		if (Now() == '\n') {
			GoNext();
			return prop;
		}

		return prop;
	}

	public List<TscnEntry> Parse(string source) {
		input = source.AsMemory();
		_result = [];

		SkipWhitespace();

		while (true) {
			if (Now() == '\0') {
				break;
			}

			if (Now() == '[') {
				var line = ParseHeader();
				if (line.ResType == "node") {
					line.Data.TryGetValue("parent", out var parent);
					line.Data.TryGetValue("name", out var name);

					/*if (parent == null) {
						line.IsRoot = true;
						line.Path = ".";
					}
					else if (parent.rawValue.ToString() == ".") {
						line.Path = name?.rawValue;
					}
					else {
						line.Path = parent?.rawValue + '/' + name?.rawValue;
					}

					if (parent?.rawValue == ".") {
						line.IsTopLevel = true;
					}

					if (line.IsRoot) {
						_root = line;
						_nodes_by_path["."] = line;
					}
					else {
						_nodes_by_path[line.Path] = line;
						line.Parent = _nodes_by_path[parent.rawValue];
						line.Parent.Children.Add(line);
					}*/
				}

				SkipWhitespace();
				continue;
			}

			if (Now() == '\n') {
				SkipWhitespace();
				AddEmpty();
				continue;
			}

			{
				var line = ParseProp();
				SkipWhitespace();
				continue;
			}
		}

		if (Now() != '\0') {
			throw Error("Not parsed");
		}

		return _result;
	}
}
