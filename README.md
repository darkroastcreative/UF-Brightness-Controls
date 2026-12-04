# UF Brightness Controls

A simple tool providing brightness controls on Windows for buttonless LG UltraFine displays.

## The Problem

LG made a family of UltraFine displays designed for use with macOS which connect via Thunderbolt or USB Type C and feature no physical buttons or controls. These displays work great with Macs, but pose challenges when used with Windows machines because the operating system can't control their brightness by itself. I learned this the hard way when I moved my trusty UltraFine 5K from my main desk down to my (much smaller) "gaming" desk, where I use a Windows-based machine. I found a tool to set a static brightness level on the UltraFine display, but quickly noticed how much I missed the automatic brightness control that macOS provided for the display.

## Enter UF Brightness Controls

UF Brightness Controls aims to address the shortcomings of using the buttonless UltraFine displays on Windows by allowing users to control the brightness of their displays (or let the tool manage brightness on their behald using the UltraFine's built-in ambient light sensor).

## ⚠️ THIS PROJECT IS IN EARLY DEVELOPMENT ⚠️

As of right now, this project is in early development. As such, it's incomplete and likely has bugs. In addition, it doesn't include support for managing the brightness of multiple UltraFine displays connected to a single PC. Please use these early builds at your own risk and (if you're feeling generous) consider reporting any bugs or issues you encounter if you do.

## Planned Features

### Select Brightness Control Method

Users will be able to select either a static brightness level 0%-100% or dynamic brightness (which uses the built-in ambient light sensor on the UltraFine display to dynamically set a relatively comfortable brightness level as lighting conditions change).

### Dynamic Brightness Control

Using the ambient light sensor built into the UltraFine display, the tool will dynamically change the display's brightness level to align with the ambient light in the space it's in.

#### Custom Dynamic Brightness Constraints

Users can set the minimum and maximum brightness levels that the dynamic brightness control can use. Great for ensuring you don't burn out your retinas!
