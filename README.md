# GIBS.Module.Florist

## Category and flower detail page titles

Category views set the browser page title to the selected occasion (for example,
`Birthday`). Detail views use the flower name instead; missing records or blank
names fall back to the selected occasion. Titles update when query parameters
change using Oqtane's `ModuleBase.SetPageTitle` helper and are HTML-encoded for
Oqtane's head markup. The component also renders a hidden title attribute, which
`Module.js` observes to synchronize the browser title across rendering-mode
boundaries. Razor encodes the attribute and JavaScript assigns the decoded value
as text. No title-update JavaScript interop round trip is required, avoiding
cancellation errors when a server circuit disconnects or times out. Unrelated
renders do not reapply the title, and removing the module leaves the next page's
title alone.