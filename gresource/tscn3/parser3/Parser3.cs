using System.Diagnostics;

namespace gdt.gresource.tscn3.parser3;

public enum TscnKeyType {
	Property,
	PropertyGodot3,
	Header,
}

public ref struct TscnKey(ReadOnlySpan<char> value, TscnKeyType type) {
	public required ReadOnlySpan<char> value = value;
	public required TscnKeyType type = type;

	public string ToTxt() {
		return $"{type}: {value}";
	}
}

public enum TscnValueType {
	String,
	StringName,
	Number,
	Array,
}

public ref struct TscnValue(ReadOnlySpan<char> value, TscnValueType type) {
	public required ReadOnlySpan<char> value = value;
	public required TscnValueType type = type;

	public TscnValue Trim() {
		value = value[1..^1];
		return this;
	}

	public bool TryParseContainer(out TscnValue inner) {
		if (type != TscnValueType.Array) {
			inner = default;
			return false;
		}

		var p = new Parser3(value);

		if (p.TryParseArray(out var parsed)) {
			inner.value = parsed.value.ToArray();
			inner.type = parsed.type;
			return true;
		}

		inner = default;
		return false;
	}

	public string ToTxt() {
		return $"{type}: {value}";
	}
}

public ref struct Parser3(in ReadOnlySpan<char> inputInput) {
	int at = 0;
	ReadOnlySpan<char> input = inputInput;

	public delegate void OnKeyT(TscnKey key);

	public delegate void OnValueT(TscnValue value);

	public delegate void OnPropertyT(TscnKey key, TscnValue value);

	public delegate void OnHeaderT(ReadOnlySpan<char> type);

	public OnKeyT? OnKey { get; set; }
	public OnValueT? OnValue { get; set; }
	public OnPropertyT? OnProperty { get; set; }
	public OnHeaderT? OnHeader { get; set; }

	public bool TryParseHeader(out ReadOnlySpan<char> type) {
		if (Now() != '[') {
			type = default;
			return false;
		}

		TryParseValue(out TscnValue valType);
		type = valType.value;

		if (Now() == ']') {
			at++;
			return true;
		}

		for (; at < input.Length; at++) {
			TrySkipWhiteSpace();

			if (TryParseValue(out TscnValue val)) {
				OnKey?.Invoke(new TscnKey {
					value = val.value,
					type = TscnKeyType.Header,
				});
			}


			if (Now() == ']') {
				at++;
				return true;
			}

			TrySkipWhiteSpace();
			if (Now() == '=') {
				at++;
			}
			else {
				throw Error("syntax error. expected =. but got " + Now());
			}

			TrySkipWhiteSpace();

			if (TryParseValue(out TscnValue str)) {
				OnValue?.Invoke(str);
			}

			var value = ReadUntil(out var len, ']', ' ');
			//header._Add(new Result() { type = TscnValueType.HeaderKey, value = value, raw = [] });

			if (Now() == ' ') {
				at++;
			}
		}

		return false;
	}

	public bool TryParseProperty(out TscnKey key, out TscnValue value) {
		if (at >= input.Length) {
			key = default;
			value = default;
			return false;
		}

		var outData = input[at..];
		var sepAt = outData.IndexOf('=');

		if (sepAt == -1) {
			throw new Exception();
		}

		outData = outData[..sepAt].TrimEnd();
		key.value = outData;
		key.type = TscnKeyType.Property;

		at += sepAt + 1;

		TrySkipWhiteSpace();
		TryParseValue(out var tscnValue);
		value = tscnValue;
		OnProperty?.Invoke(key, value);

		if (at < input.Length) {
			if (Now() == '\r') {
				at++;
			}
		}

		if (at < input.Length) {
			if (Now() == '\n') {
				at++;
			}
		}

		return true;
	}

	public bool TryParseValue(out TscnValue value) {
		TrySkipWhiteSpace();

		if (TryParseString(out var str)) {
			value = str;
			OnValue?.Invoke(value);
			return true;
		}
		else if (TryParseNumber(out var num)) {
			value = num;
			OnValue?.Invoke(value);
			return true;
		}
		else if (TryParseArray(out var arr)) {
			value = arr;
			OnValue?.Invoke(value);
			return true;
		}

		throw Error("syntax error");
	}

	public bool TrySkipWhiteSpace() {
		if (!char.IsWhiteSpace(Now())) {
			return false;
		}

		for (; at < input.Length; at++) {
			if (char.IsWhiteSpace(Now())) {
				continue;
			}

			break;
		}

		return true;
	}

	public bool TryParseArray(out TscnValue arr) {
		if (Now() != '[') {
			arr = default;
			return false;
		}

		var dataAt = input[at..];
		var startAt = at;
		at++;

		if (Now() == ']') {
			var len = at - startAt;
			arr.value = dataAt[..len];
			arr.type = TscnValueType.Array;
			at++;
			return true;
		}

		for (; at < input.Length; at++) {
			if (Now() == ',') {
				at++;
			}

			if (Now() == ']') {
				at++;
				var len = at - startAt;
				arr.value = dataAt[..len];
				arr.type = TscnValueType.Array;
				return true;
			}

			var val = TryParseValue(out var value);

			if (Now() == ']') {
				at++;
				var len = at - startAt;
				arr.value = dataAt[..len];
				arr.type = TscnValueType.Array;
				return true;
			}
		}

		throw Error("expect array");
	}

	public bool TryParseString(out TscnValue str) {
		if (Now() != '"') {
			str = default;
			return false;
		}


		var dataAt = input[at..];
		var startAt = at;
		at++;

		for (; at < input.Length; at++) {
			if (Now() == '"') {
				at++;
				var len = at - startAt;
				str.value = dataAt[..len];
				str.type = TscnValueType.String;

				return true;
			}

			if (Now() == '\\') {
				at++;
				if (Now() == '"') {
					at++;
				}
			}
		}

		str = default;
		return false;
	}

	public bool TryParseNumber(out TscnValue num) {
		if (Now() == '-') {
		}
		else if (char.IsDigit(Now())) {
		}
		else {
			num = default;
			return false;
		}

		var dataAt = input[at..];
		var startAt = at;
		for (; at < input.Length; at++) {
			if (char.IsDigit(Now())) {
				continue;
			}

			break;
		}

		num.value = dataAt[..(at - startAt)];
		num.type = TscnValueType.Number;
		return true;
	}


	private char Now() => input[at];

	public bool ReadUntil(out int len, params char[] chars) {
		var startAt = at;

		for (; at < input.Length; at++) {
			if (chars.Contains(Now())) {
				len = at - startAt;
				return true;
			}
		}

		throw Error("Syntax error");
	}

	Exception Error(string msg) {
		var pre = input[(at - 3)..(at - 1)];
		var line = new char[pre.Length].Select(i => '-');

		return new Exception($"""
							SyntaxError: {msg} at {at} in '{input}'
							{input[(at - 3)..(at - 1)]}{input[at]}
							{string.Join("", line)}^
							""");
	}
}

class Run {
	private static string data1 = """
								a1 = "b1"
								c2 = "d2"
								""";

	public static void Run1() {
		var parser = new Parser3(data1.AsSpan());

		parser.TryParseProperty(out var key, out var value);
		var k = key.value.ToString();
		Debugger.Break();
	}
}
