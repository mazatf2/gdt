using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using gdt.gresource.tscn2.parser;
using gdt.gresource.tscn3.parser3;

namespace td.gresource.tscn3.benchmark;

[MemoryDiagnoser]
public class CsvParsingBenchmarks {
	private string _inputData = "";

	[GlobalSetup]
	public void Setup() {
		var sb = new StringBuilder();
		for (int i = 0; i < 8; i++) {
			sb.AppendLine($"""
							key{i} = {i}
							key{i} = [{i}, [11{i}, 22{i}]]
							""");
		}

		_inputData = sb.ToString();
	}

	[Benchmark]
	public int ParseWithAllocs() {
		var count = 0;
		var parser = new ParseTscn();
		var res = parser.Parse(_inputData);
		count += res.Count + 1;

		return count;
	}

	[Benchmark]
	public int ParseWithRefStruct1() {
		var parser = new Parser3(_inputData.AsSpan());
		var count = 0;

		while (parser.TryParseProperty(out var key, out var value)) {
			count += key.value.Length > 1 ? 1 : 0;
			count += value.value.Length > 1 ? 1 : 0;
		}

		return count;
	}
	
	[Benchmark]
	public int ParseWithCb1() {
		var parser = new Parser3(_inputData.AsSpan());
		var count = 0;

		void KeyCb(TscnKey key) {
			count += key.value.Length > 1 ? 1 : 0;
		}

		void ValueCb(TscnValue value) {
			count += value.value.Length > 1 ? 1 : 0;
		}
		//while (parser.TryParseProperty2(KeyCb, ValueCb)) {
		//	count++;
		//}
		return count;
	}
}

public class Benchmark {
	public static void Main(string[] args) {
		var summary = BenchmarkRunner.Run<CsvParsingBenchmarks>();
	}
}
