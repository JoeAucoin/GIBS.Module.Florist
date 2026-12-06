# GIBS.Module.Florist

## Category and flower detail page titles

Category views set the browser page title to the selected occasion (for example,
`Birthday`). Detail views use the flower name instead; missing records or blank
names fall back to the selected occasion. Titles update when query parameters
change using Oqtane's `ModuleBase.SetPageTitle` helper and are HTML-encoded for
Oqtane's head markup. After interactive rendering and module script registration,
`GIBS.Florist.setPageTitle` also updates the browser title across rendering-mode
boundaries. The title is passed as text, without `eval` or initialization-time
JavaScript interop.