---
name: documentation-snippets
description: "Find, resolve, link, create, update, and remove external Telerik UI for WPF documentation snippets. Use when working with snippet IDs, source regions, article code examples, or the snippets projects."
---

# Documentation Snippets

The `snippets/` folder contains the source for external code examples. `docs-builder.yml` configures it as `external-snippets-path`. The projects provide compilation context, not a production application architecture. Some older files contain unrelated examples, placeholders, and build-only scaffolding.

## Find and Resolve

1. Read the article and record its exact `<snippet id='...' />` references or `{{source=... region=...}}` references. Inline fenced code needs no source lookup.
2. Select one source root: use an explicit `--snippets-root` first; otherwise, use this repository's `snippets/` folder for its articles. For articles in other repositories, use `DOCS_CODE_ROOT_URL` when available. Do not infer a remote URL from `docs-builder.yml` or silently fall back to another revision.
3. Search the selected root recursively for each exact ID. For a source-region reference, use the exact source path relative to that root and the named region. Inspect file contents, not only filenames.
4. Read the text between matching `>>` and `<<` markers, or the exact named region, with the surrounding article. Inspect surrounding source when needed to understand dependencies; do not treat legacy scaffolding as recommended application design.
5. Compare every exact match. Existing XAML regions can be mirrored across C# and Visual Basic projects. Identical regions represent the same excerpt; report their paths. If they differ and article context does not identify the intended source, report the ambiguity and leave it unresolved. Report missing or inaccessible sources and skip claims that depend on them.

Markers use the source language's comments. These are illustrative fragments, not complete samples:

```csharp
// >> example-id-cs
gridView.ItemsSource = customers;
// << example-id-cs
```

```xml
<!-- >> example-id-xaml -->
<telerik:RadGridView x:Name="gridView" />
<!-- << example-id-xaml -->
```

Visual Basic uses `' >> example-id-vb` and `' << example-id-vb`. The ID must match the article reference exactly.

## Organize New Examples

Place new examples in an article-specific folder under the relevant control in each language project. Keep related XAML, code-behind, viewmodels, models, and sample data together. Choose descriptive scenario, file, namespace, and type names. Separate distinct examples into files or subfolders when useful.

For example, an article could have matching `SamplesCS/GridView/CustomerDataBinding/` and `SamplesVB/GridView/CustomerDataBinding/` folders containing `CustomerGrid.xaml`, its language-specific code-behind, `CustomerViewModel`, and `Customer`. These paths are illustrative. Keep XAML `x:Class`, code-behind namespaces, partial classes, named elements, and resources consistent.

Prefer coherent, runnable scenarios when the topic warrants them. Avoid arbitrary wrappers, unrelated examples, and no-op implementations that misrepresent behavior. Put unavoidable build-only scaffolding in clearly named types or files outside marked regions where possible. In the article, label fragments and explain their prerequisites and insertion points.

Use the existing language projects by default. A folder does not isolate compilation or automatically make a window launchable. Create a separate project only when the example requires distinct dependencies or other project-level isolation. Do not reorganize legacy examples merely to apply the new layout.

## Create and Link

1. Review the article, related examples, and affected project. Choose a descriptive ID following the article's existing naming pattern and the appropriate `-cs`, `-vb`, or `-xaml` suffix. Search for exact existing IDs before introducing one.
2. Put the intended excerpt between matching start and end markers in the correct source language. Add a matching `<snippet id='...' />` reference in the article and explain the excerpt's role and necessary context.
3. Prefer one marked source per new ID. If both language projects need equivalent XAML, keep the second copy unmarked unless the documentation pipeline requires otherwise. Verify that the pipeline resolves the marked copy.
4. Check that excerpts show the intended code and that their IDs, language variants, and article references match exactly. Follow the validation steps below.

## Update

Find the exact region and all references before editing. Preserve IDs and markers unless the requested change requires a coordinated update to all affected references. Compare mirrored regions and update all intended copies consistently; resolve differing copies before making code-dependent claims. Change only the relevant source and article context, then verify the resulting excerpts and references.

## Remove

Search all articles for exact ID references, and inspect any source-region references, other marked regions, and project dependencies that use the same code. Remove the requested article reference without affecting other references. Remove markers, code, files, or supporting types only when they are no longer needed by another article, snippet, or project code and their removal is within the request's scope. Keep shared or still-referenced code intact. Verify that remaining references resolve and that affected projects still compile.

## Validate

Verify matching marker pairs, exact article references, and changed excerpts. Inspect project files for target frameworks, dependencies, and exclusions; do not silently remove exclusions. Build the affected included code or the solution on Windows with a compatible .NET SDK and the required Telerik package access and license setup. From the repository root:

```powershell
dotnet build .\snippets\DocumentationCode.sln
```

Check relevant runtime behavior separately when the change requires it. Projects have their own startup and shared resources, so arrange an appropriate host and theme setup rather than assuming every window is launchable. A project build validates only included code; it does not prove that every region compiles independently, is complete, or works at runtime. Report excluded files, unresolved IDs, unavailable pipeline checks, and builds or runtime checks not performed.
