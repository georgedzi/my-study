namespace TechKnowledgeTester.Business.Results;

/// <summary>One thing wrong with submitted content (grading.md "Validation errors").</summary>
/// <param name="Code">One of <see cref="ErrorCodes"/>.</param>
/// <param name="Path">JSON Pointer into what was submitted, such as /answer/optionId.</param>
/// <param name="Message">What is wrong and how to fix it.</param>
public sealed record ValidationError(string Code, string Path, string Message);
