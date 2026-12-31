# Weave — VRChat avatar skills for Codex

[简体中文](../README.md) · English · [日本語](ja.md) · [Browse on skills.sh](https://www.skills.sh/thesatchel/weave) · [Download skills ZIP](https://github.com/TheSatchel/Weave/releases/latest/download/Weave-Codex-Skills.zip)

Weave helps you fit clothing in Blender, diagnose clipping in Unity, and connect outfit toggles to a VRChat Expressions Menu. Start with the free SDK sample or bring your own licensed avatar. The four skills work independently.

## Install the skills

For a manual install, download `Weave-Codex-Skills.zip` from the [latest release](https://github.com/TheSatchel/Weave/releases/latest). Copy the desired `vrchat-*` folders into your project's `.agents/skills/` directory. For example, the menu skill should be at `.agents/skills/vrchat-menu/SKILL.md`. Save any local changes before replacing an existing skill.

Each skill in the v0.1.1 ZIP includes its license. The referenced [NOTICE.md](https://github.com/TheSatchel/Weave/blob/v0.1.1/NOTICE.md) lives at the root of the full source archive. The skills ZIP does not include Weave's `.gitignore`.

For the CLI, install [Git](https://git-scm.com/downloads) and [Node.js](https://nodejs.org/) with npm and npx. [Skills CLI 1.13.1](https://registry.npmjs.org/skills/1.13.1) requires Node.js 22.20.0 or later. Open a terminal in your project root to install all four skills from the default branch.

```sh
npx skills add TheSatchel/Weave --skill "*" -a codex
```

To match the v0.1.1 ZIP, use `npx skills@1.13.1 add TheSatchel/Weave@v0.1.1 --skill "*" -a codex` instead.

For just the menu skill, use `npx skills add TheSatchel/Weave --skill vrchat-menu -a codex`. To browse before installing, use `npx skills add TheSatchel/Weave --list`.

If you [downloaded the full repository](https://github.com/TheSatchel/Weave/archive/refs/heads/main.zip), open the extracted folder containing `.agents/` in Codex. It already includes the skills. Type `$` to select one. Open your separate avatar project in Unity Hub.

> The author recommends **6.3 Astra Ultra**. In the author's production tests, one avatar used roughly **5%–15% of the weekly Pro500 allowance** on average. Scope and revision count affect usage.

## Start without buying a model

1. On Windows, install [VRChat Creator Companion](https://vrchat.com/download/vcc) and create a project with the **Avatar** template. On macOS or Linux, open the [official Avatar project template](https://github.com/vrchat-community/template-avatar) in Unity Hub. Choose [VRChat's supported Unity version](https://creators.vrchat.com/sdk/upgrade/current-unity-version/).
2. In Unity, open **VRChat SDK → Samples → Avatar Dynamics Robot Avatar**. Select the avatar root in the Hierarchy. Find **VRC Avatar Descriptor** in the Inspector and look at **Expressions** and **Playable Layers**. You can explore these settings without uploading anything.
3. For your own outfit, look for an editable, rigged base with the body mesh intact under the clothes. Check the exact avatar version and modification terms. The [base model guide](base-models.md) covers BOOTH, Jinxxy and VRoid Studio. The [setup guide](install.md) covers Blender, Unity and SDK dependencies.

## Pick a skill and try a prompt

Copy a prompt into Codex and specify your working scene or reference files. The detailed guides linked below are in Chinese.

| Skill | Example prompt |
| --- | --- |
| [Avatar setup](../.agents/skills/vrchat-avatar/SKILL.md) | `$vrchat-avatar Inspect this scene without editing it. Which Prefab, body mesh, menu and FX controller does the active avatar use?` |
| [Blender outfit fitting](../.agents/skills/vrchat-wardrobe/SKILL.md) | `$vrchat-wardrobe Plan a removable jacket over this shirt. Where should I leave room for the shoulders and elbows when the arms lift?` |
| [Clothing clipping](../.agents/skills/vrchat-garment-fit/SKILL.md) | `$vrchat-garment-fit Compare these sleeve cross sections and side views. Does the line come from clipping, a fold or the shader outline?` |
| [Expressions Menu and FX](../.agents/skills/vrchat-menu/SKILL.md) | `$vrchat-menu Trace the shoe toggle through FX. Why does it reset my socks? Suggest a fix that preserves the current sync budget.` |

### Why does the sleeve clip when the elbow bends?

Compare the same camera view at rest, halfway through the bend and at full flexion. If the sleeve stays behind, inspect its bone references. If it follows the arm but clips halfway, compare the skin weights around the elbow. A red patch in a depth view shows overlap from that angle. Use adjacent cross sections to see where the surfaces cross.

The [capture guide](../.agents/skills/vrchat-garment-fit/references/figures.md) covers Python, Pillow, ImageMagick 7 and fonts. New captures require a bound Prefab with separate body and garment renderers. Existing PNGs or TSVs can be processed without Unity.

### Why does the menu toggle light up while the coat stays hidden?

Follow the parameter from the menu through Expression Parameters, the FX transition and the animation clip's object path. For a simple toggle, use the same Bool name throughout, such as `Clothing/Coat`. When the coat comes off, restore any body areas hidden exclusively by the coat.

See [your first removable coat](workflow.md) and [menu states and parameter sync](../.agents/skills/vrchat-menu/references/menu.md). For a local preview, use **Build & Test**. **Build & Publish** uploads the avatar even if you select Private.

## Privacy and license

Only the full Weave repository includes an ignore rule for `local/`. If you installed individual skills, run the capture examples in a private directory outside your repository and replace the skill path with its actual location. Keep models, captures and logs private. Git ignore rules do not control what an online assistant can access. Check asset permissions before sharing files. Weave bundles no models, textures or SDKs. [MITNC-1.0](../LICENSE) restricts certain parties and uses. Third-party assets retain their own [terms](../NOTICE.md).
