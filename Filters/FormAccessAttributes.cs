namespace New_ShouhinKanri.Filters
{
    // Every logged-in user can open this controller / action: no Form Access check.
    // Use for pages that are not forms in Form List (Dashboard, Logout).
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class SkipFormAccessAttribute : Attribute
    {
    }

    // Check Form Access against this form's Path instead of the request URL.
    // Use for code that belongs to a form but has another URL, e.g. the API calls
    // made by a page: [FormAccess("/ItemImport")] on ItemImportApiController.
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class FormAccessAttribute : Attribute
    {
        public string Path { get; }

        public FormAccessAttribute(string path) => Path = path;
    }
}
