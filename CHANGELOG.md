# Changelog

All notable changes to this project are documented here. The format is based on
[Keep a Changelog](https://keepachangelog.com/), and the project follows
[Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.4.1] - 2026-12-17

### Changed
- The default engine is now labelled "Google + MyMemory" in the settings, and the README's
  privacy section says plainly when text is sent to Google and when to MyMemory.

### Fixed
- The crosshair for picking a region is now white with a dark outline, so it stays easy to
  see over any page. The Windows crosshair it replaces faded out over light pages (#47).
- Starting WinLens while it is already running no longer opens a second copy with its own
  tray icon. The running copy opens its control panel instead, or translates with
  `--translate` (#47).

## [1.4.0] - 2026-12-01

### Added
- On the overlay, <kbd>Ctrl</kbd> + <kbd>C</kbd> copies the whole translation, top to bottom.
- Hold <kbd>Space</kbd> on the overlay to see the original text; release it to bring the
  translation back.
- Press <kbd>Esc</kbd> while the spinner shows to cancel a translation that is taking too long.

### Changed
- A sentence that wraps over several lines is now translated as one sentence instead of line
  by line, so it keeps its meaning and reads naturally. The translation is laid back over the
  same lines. Menus, lists and chat messages are still translated one line at a time (#42).
- A translation longer than the original no longer comes out tiny or cut off. A title, a menu
  entry or a chat message first uses the free space next to it, then goes onto a second or
  third row, and only after that gets a smaller font. This shows most from Chinese or Japanese
  into English and other European languages.
- A new look across the app: cleaner control panel, tray menu, overlay bar and loading
  indicator, with a single accent colour and simple line icons.
- WinLens follows the Windows light or dark mode, and switches as soon as Windows does.
  **Theme** in the control panel can also keep it always light or always dark.
- The tray menu shows the current shortcuts next to **Translate screen** and
  **Translate region**; **Open WinLens** is now **Settings**.
- The control panel has a **Region** button next to **Translate screen**, and shows each
  shortcut as keys: click it to change it.
- "Detect text in" is now **Translate from**, and the link to add OCR languages moved to the
  bottom of that list.

### Fixed
- The box behind a translation takes the exact colour of a flat background, so it no longer
  shows as a slightly lighter or darker patch next to other text or near the edge of a card.
- Small text at 125 % and 150 % display scaling no longer loses the bottoms of letters like g, p and y.
- Chinese and Japanese text no longer gets stray spaces between characters from Windows OCR (#39).
- The app stays responsive while it reads a large screen, and an error while showing the
  overlay closes the overlay instead of the whole app (#36).
- Fewer wasted retries and wrong results with LibreTranslate, the local model and MyMemory (#35).

## [1.3.0] - 2026-10-14

### Added
- Region capture: a second shortcut (default <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>R</kbd>)
  lets you drag a rectangle and translate just that area.
- Choice of translation engine. Google stays the default and still needs no setup; you can
  now use your own LibreTranslate server or a local AI model (Ollama, LM Studio, llama.cpp),
  so your text never leaves your PC. "Test connection" checks the settings, and API keys are
  stored encrypted for your Windows account.
- Shortcuts are edited inline in the settings window, with a clear message when a
  combination is reserved by Windows or already taken.

### Changed
- The translate shortcut reads only the monitor your cursor is on, so your other screens stay
  usable while a translation is open.
- A whole screen is translated in one request instead of one request per line: faster, and far
  fewer "too many requests" errors from Google. Translations are the same or slightly better,
  since each line keeps its neighbours as context.
- OCR picks recognizers by the script they actually read (Cyrillic, Greek, Arabic, Hebrew,
  Devanagari, Thai and CJK), instead of only Latin vs CJK.
- The first-run target language follows the Windows display language.
- A tidier settings window: shorter engine names and less explanatory text.

### Fixed
- Overlays, the region selector and the spinner stay on the right screen, at the right size, on
  multi-monitor setups with different scaling.
- Switching the overlay language twice in a row no longer mixes the two languages, and an error
  there no longer closes the app.
- MyMemory quota and error messages are no longer shown as if they were translations.
- A settings file briefly locked by antivirus or OneDrive is no longer reset to defaults, and a
  damaged one is kept as `settings.json.bad`.
- Global shortcuts no longer stay disabled after leaving the shortcut editor half-way.
- "Launch at startup" shows the real state, including when it was disabled in Task Manager.
- "Translate now" in the settings window brings the window back afterwards.
- After a failed translation, the spinner no longer covers the error message.
- Memory used for the screenshot is fully returned after each translation.
- Scrolling the settings with the pointer over a dropdown no longer changes its selection.

## [1.2.0] - 2026-05-25

### Added
- Full set of around 100 translation target languages (was 12). Pick any of them directly;
  the dropdown supports type-to-jump.
- Your most-recently-used target languages are pinned to the top of the picker for quick switching.

### Changed
- The overlay's right-click menu now matches the dark theme, and the text-selection highlight
  is clearer so you can see what you're selecting.

### Removed
- The translation-provider note in the settings footer.

## [1.1.1] - 2026-05-25

### Performance
- Memory is now released after each translation. The overlay frees the full-screen screenshot
  and per-line boxes on close, the reclaim runs once the window is torn down, and the working
  set is trimmed so the process returns to a few MB at idle instead of lingering around 200 MB.

## [1.1.0] - 2026-05-25

### Added
- "Translating…" spinner while a capture is being processed, so it's clear work is happening.
- The app logo is now used as the brand mark in the control panel and the translation overlay.

### Changed
- OCR recognizers now run in parallel instead of one after another, so a multi-language screen
  translates noticeably faster.

### Performance
- Idle memory dropped from about 350 MB to about 94 MB, and the per-translation spike is lower.
  The screenshot is now copied once on its way to the OCR engine instead of several times, and
  the large buffers from each cycle are reclaimed afterwards.

## [1.0.0] - 2026-05-25

First public release.

### Added
- In-place screen translation: press a global hotkey and every on-screen line is translated
  over the original, with a matched background and an auto-fit font.
- System-tray app with a dark control panel (target language, hotkey, source language,
  launch at startup, translate now).
- Translation overlay with a live target-language picker, and copy original / translation.
- Windows OCR pipeline with a multi-script auto mode: it runs every installed recognizer and
  keeps the blocks each one reads well (Latin and CJK on the same screen), then drops overlaps.
- 2x upscaling before OCR for better accuracy on small UI text.
- "Add OCR languages in Windows" link; installed packs are detected live.
- Per-monitor-v2 DPI awareness and multi-monitor virtual-screen capture.
- `--settings` and `--translate` command-line flags.

[1.4.1]: https://github.com/marco-beltrame/WinLens/releases/tag/v1.4.1
[1.4.0]: https://github.com/marco-beltrame/WinLens/releases/tag/v1.4.0
[1.3.0]: https://github.com/marco-beltrame/WinLens/releases/tag/v1.3.0
[1.2.0]: https://github.com/marco-beltrame/WinLens/releases/tag/v1.2.0
[1.1.1]: https://github.com/marco-beltrame/WinLens/releases/tag/v1.1.1
[1.1.0]: https://github.com/marco-beltrame/WinLens/releases/tag/v1.1.0
[1.0.0]: https://github.com/marco-beltrame/WinLens/releases/tag/v1.0.0
