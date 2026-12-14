![Inferno Window Man Logo](/infernos-window-man/assets/infernos-window-man-icon.png)

# Inferno Window Man

Inferno Windows Man is a simple Inferno OS style windows resizing utility that lets you draw a box to resize any window!!

![Inferno Window Man Showcase](/infernos-window-man/assets/infernos-window-man-usage.gif?raw=true)

## Usage

- Grab the latest version from the release page as an executable or compile it yourself.
- You can launch your executable however you want! Some methods are:
  - Use [PowerToys Keyboard Manager](https://learn.microsoft.com/en-us/windows/powertoys/keyboard-manager).
  - Use [Autohotkey](https://www.autohotkey.com/).
  - or simply create a shortcut and assign a shortcut key from the properties.

> [!Note]
> To resize elevated applications IWM must also be elevated. So if you are using PowerToys or a similar method make sure it launches IWM with privileges.


> [!Note]
> If PowerToys isn't already running with privileges it will ask you permission to launch IWM every time so make sure it is also elevated.

## Features

IWM is pretty barebones because the main inspiration for it is Inferno OS which is also pretty barebones but IWM still has some featues.
- Customization: You can change the opacity, rectangle color and line thickness using command line arguments. For example:
```
infernos-window-man.exe --color "#ff9900" --opacity 0.6 --line-thickness 5
```
- Change target display: If you have more than one displays you can use the default Windows shortcut for moving apps to different displays `Win+Shift+Right`. Because the overlay is just a fancy window this will work.
