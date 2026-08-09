#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.OpenApi@10.0.10
#:package Swashbuckle.AspNetCore.SwaggerUI@10.2.3
#:project ../data/data.csproj
#:project ../../../shared/gdt.shared.csproj
using gdt.gresource.forastro.data.res.godot_mono_extension_api.builtin_class_member_offsets;
using gdt.gresource.forastro.data.res.godot_mono_extension_api.builtin_class_sizes;
using gdt.gresource.forastro.data.res.godot_mono_extension_api.builtin_classes;
using gdt.gresource.forastro.data.res.godot_mono_extension_api.classes;
using gdt.gresource.forastro.data.res.godot_mono_extension_api.global_constants;
using gdt.gresource.forastro.data.res.godot_mono_extension_api.global_enums;
using gdt.gresource.forastro.data.res.godot_mono_extension_api.header;
using gdt.gresource.forastro.data.res.godot_mono_extension_api.native_structures;
using gdt.gresource.forastro.data.res.godot_mono_extension_api.singletons;
using gdt.gresource.forastro.data.res.godot_mono_extension_api.utility_functions;
using gdt.gresource.forastro.data.res.godot_repos;
using gdt.shared;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
	.AddJsonOptions(opts => {
		opts.JsonSerializerOptions.IncludeFields = true;
		opts.JsonSerializerOptions.IndentCharacter = '\t';
		opts.JsonSerializerOptions.WriteIndented = true;
	});
builder.Services.ConfigureHttpJsonOptions(opts => {
	opts.SerializerOptions.IncludeFields = true;
	opts.SerializerOptions.IndentCharacter = '\t';
	opts.SerializerOptions.WriteIndented = true;
});
builder.Services.AddOpenApi();

var app = builder.Build();
app.MapOpenApi(); //http://localhost:5000/openapi/v1.json
//http://localhost:5000/swagger
app.UseSwaggerUI(opts => {
	opts.SwaggerEndpoint("/openapi/v1.json", "v1");
});
app.UseDeveloperExceptionPage();

var docClasses = DocClassesIndexByFilename.LoadAllToObj();

var builtin_class_member_offsets = BuiltinClassMemberOffsets.LoadAll();
var builtin_class_sizes = BuiltinClassSizes.LoadAll();
var builtin_classes = BuiltinClasses.LoadAll();
var classes = Classes.LoadAll();
var global_constants = GlobalConstants.LoadAll();
var global_enums = GlobalEnums.LoadAll();
var header = Header.LoadAll();
var native_structures = NativeStructures.LoadAll();
var singletons = Singletons.LoadAll();
var utility_functions = UtilityFunctions.LoadAll();

List<Type> t = [
	//typeof(BuiltinClassMemberOffsets),
	//typeof(BuiltinClassSizes),
	typeof(BuiltinClasses),
	typeof(Classes),
	typeof(GlobalConstants),
	typeof(GlobalEnums),
	//typeof(Header),
	typeof(NativeStructures),
	typeof(Singletons),
	typeof(UtilityFunctions),
];
var t1 = t.Select(i => {
	var jsonkey = i.GetField("JsonKey").GetValue(null);
	// language=cs
	return $$"""
			app.MapGet("/api/extension_api/{{jsonkey}}/", () => {{jsonkey}}.Select(i => i.Name));
			app.MapGet("/api/extension_api/{{jsonkey}}/{className}", (string className) => {{jsonkey}}.Find(i => i.Name == className));
			""";
}) | (s => string.Join("\n", s));

app.MapGet("/api/extension_api/builtin_classes/", () => builtin_classes.Select(i => i.Name));
app.MapGet("/api/extension_api/builtin_classes/{className}", (string className) => builtin_classes.Find(i => i.Name == className));
app.MapGet("/api/extension_api/classes/", () => classes.Select(i => i.Name));
app.MapGet("/api/extension_api/classes/{className}", (string className) => classes.Find(i => i.Name == className));
app.MapGet("/api/extension_api/global_constants/", () => global_constants.Select(i => i.Name));
app.MapGet("/api/extension_api/global_constants/{className}", (string className) => global_constants.Find(i => i.Name == className));
app.MapGet("/api/extension_api/global_enums/", () => global_enums.Select(i => i.Name));
app.MapGet("/api/extension_api/global_enums/{className}", (string className) => global_enums.Find(i => i.Name == className));
app.MapGet("/api/extension_api/native_structures/", () => native_structures.Select(i => i.Name));
app.MapGet("/api/extension_api/native_structures/{className}", (string className) => native_structures.Find(i => i.Name == className));
app.MapGet("/api/extension_api/singletons/", () => singletons.Select(i => i.Name));
app.MapGet("/api/extension_api/singletons/{className}", (string className) => singletons.Find(i => i.Name == className));
app.MapGet("/api/extension_api/utility_functions/", () => utility_functions.Select(i => i.Name));
app.MapGet("/api/extension_api/utility_functions/{className}", (string className) => utility_functions.Find(i => i.Name == className));

app.MapGet("/api/extension_api/builtin_class_member_offsets/", () => builtin_class_member_offsets.Select(i => i.BuildConfiguration));
app.MapGet("/api/extension_api/builtin_class_member_offsets/{buildConfiguration}", (string buildConfiguration) => builtin_class_member_offsets.Find(i => i.BuildConfiguration == buildConfiguration));
app.MapGet("/api/extension_api/builtin_class_sizes/", () => builtin_class_sizes.Select(i => i.BuildConfiguration));
app.MapGet("/api/extension_api/builtin_class_sizes/{buildConfiguration}", (string buildConfiguration) => builtin_class_sizes.Find(i => i.BuildConfiguration == buildConfiguration));

app.MapGet("/api/extension_api/header/", () => header);

app.MapGet("/api/doc_api/", () => docClasses.Select(i => i.name));
app.MapGet("/api/doc_api/{className}", (string className) => docClasses.Find(n => n.name == className));

app.MapGet("/", () => "Hello World!");
app.Run();
