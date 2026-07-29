# Third-party code — UnitOf

Everything in this folder is **vendored third-party source**, not Filtec code. It was its own
`UnitOf` project until 2026-07-28, when it was folded into `Filtec.Converters` because nothing else
referenced it.

| | |
|---|---|
| Library | UnitOf v1.0.0.0 |
| Origin | https://github.com/Digidemic/UnitOf |
| Copyright | © 2018 DIGIDEMIC, LLC — All Rights Reserved |
| Author | Adam Steinberg of DIGIDEMIC, LLC |
| License | Apache License 2.0 — http://www.apache.org/licenses/LICENSE-2.0 |

The Apache-2.0 notice is reproduced in the header of every `.cs` file here. **Keep those headers** —
they are the license attribution, and removing them would put the repo out of compliance.

Two consequences worth knowing:

- **The single-letter files (`A.cs`, `B.cs`, … `Z.cs`) are the library's own internals**, not badly
  named Filtec classes. Don't rename or "tidy" them; that would fork the library and make future
  updates impossible to diff. Note `C`, `R` and `S` don't exist — that's upstream's numbering, not a
  missing file.
- **The namespace is still `UnitOf`**, deliberately left unchanged so the vendored source stays a
  clean copy of upstream. Only `MassConverter.cs` and `VolumeConverter.cs` consume it, both via
  `using UnitOf;`.

If this ever needs updating, prefer replacing the folder wholesale from upstream over hand-editing.
There is also an upstream package — moving to a `PackageReference` would remove the need to vendor
this at all.
