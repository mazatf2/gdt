using System.Diagnostics;
using gdt.gresource.tscn3.parser3;

namespace gdt.gresource.tscn3.test;

public class Parser3Test {
	[Test]
	public async Task Property_str1() {
		var p = new Parser3("""
							key = "value"
							""".AsSpan());

		var ok = p.TryParseProperty(out TscnKey key, out TscnValue val);
		Debug.Assert(val.type == TscnValueType.String);
		await Assert.That(val.value.ToString()).IsEqualTo("\"value\""); //only 1 TUnit.Assertions works with ref struct + ReadOnlySpan per test: "cannot be preserved across 'await' or 'yield' boundary"
		await Assert.That(ok).IsTrue();
	}

	[Test]
	public async Task Property_num1() {
		var p = new Parser3("""
							key = 11
							""".AsSpan());

		var ok = p.TryParseProperty(out TscnKey key, out TscnValue val);
		Debug.Assert(val.type == TscnValueType.Number);
		await Assert.That(val.value.ToString()).IsEqualTo("11");
		await Assert.That(ok).IsTrue();
	}

	[Test]
	public async Task Property_arr1() {
		var p = new Parser3("""
							key = [11, "aa"]
							""".AsSpan());

		var ok = p.TryParseProperty(out TscnKey key, out TscnValue val);
		Debug.Assert(val.type == TscnValueType.Array);
		await Assert.That(val.value.ToString()).IsEqualTo("""
														[11, "aa"]
														""");
		await Assert.That(ok).IsTrue();
	}

	[Test]
	public async Task Property_arr2() {
		var p = new Parser3("""
							key = [[11, 22], [33, 44], 55]
							""".AsSpan());

		var ok = p.TryParseProperty(out TscnKey key, out TscnValue val);
		Debug.Assert(val.type == TscnValueType.Array);
		await Assert.That(val.value.ToString()).IsEqualTo("""
														[[11, 22], [33, 44], 55]
														""");
		await Assert.That(ok).IsTrue();
	}

	[Test]
	public async Task Property_multi1() {
		var input = """
					key1 = 11
					key2 = [2, "a2"]
					key3 = "str3"
					""";
		ReadOnlySpan<string> res = [
			nameof(TscnKeyType.Property), "key1", nameof(TscnValueType.Number), "11",
			nameof(TscnKeyType.Property), "key2", nameof(TscnValueType.Array), """[2, "a2"]""",
			nameof(TscnKeyType.Property), "key3", nameof(TscnValueType.String), "\"str3\"",
		];

		var p = new Parser3(input.AsSpan());

		var i = 0;
		while (p.TryParseProperty(out TscnKey key, out TscnValue val)) {
			Debug.Assert(key.type.ToString() == res[i]);
			Debug.Assert(key.value == res[i + 1]);
			Debug.Assert(val.type.ToString() == res[i + 2]);
			Debug.Assert(val.value.ToString() == res[i + 3]);
			i += 4;
		}
	}
}

class Kv {
	public required string k;
	public required string v;
}
