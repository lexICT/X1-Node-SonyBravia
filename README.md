Logic Nodes for Gira X1
====

This repository contains Logic Nodes for the [Gira X1 Smart Home Server](https://www.gira.de/produkte/smart-home/gira-x1). To be honest, at the moment there is only one logic node. :)

# Sony Bravia Logic Node

Sony Bravia Android TVs have a capable [REST API](https://pro-bravia.sony.net/develop/integrate/rest-api/spec/) for controlling most of the functions. This logic nodes is a wrapper for the API.

![Drag Racing](Documentation/SonyBraviaLogicNode.png).

## Prerequisites

* Connect BRAVIA Professional Display and your PC to the same network
* Set up BRAVIA Professional Display```
* Check the IP address of the BRAVIA (e.g. 192.168.0.1)
```
[HOME] Settings Network Advanced settings Network status IP address
```
* Set “Authentication” in order to use Pre-Shared Key
```
[HOME] Settings Network Home network setup IP control Authentication Normal and PreShared Key
[HOME] Settings Network Home network setup IP control Pre-Shared Key.
```
## Parameters

### Hostname

### PinCode

### AutoRefresh

## Input

### TriggerUpdate

### PowerSet

### InputSet

### InputSetHDMI

### VolumeSet

### MuteSet

## Outputs

### Volume (Integer)

### Mute (Bool)

### Debug (String)


## Requirements, installation and usage

The library itself has no dependencies. Put it in your libs folder and include 'girf.h'.

As there is no special magic in the library it should work on all platforms the Arduino-framework is ported to. I personally tested the library on an ESP8266 and a Teensy 3.1 and 3.6.

## Todos

At the moment it's only possible to hook on the three events (alarm, test alarm and battery warning) of the RF module. The next step is to implement the option to send events to the RF module (e.g. initiate a test alarm).

## Licensing

The library is licensed unter [GNU Lesser General Public License v3](https://www.gnu.org/licenses/lgpl-3.0.en.html). The examples are licensed under [MIT license](https://opensource.org/licenses/MIT).

## Donate

I developed this library for my personal learning experience. The library is far from being perfect and probably is not even a good example of how to develop a library. Therefore, I do not ask for money, but I hope that others will develop the library and remove my mistakes. But if you absolutely want to send an attention to me, then I do like an invite for a coffee...

[![Donate button](https://www.paypal.com/en_US/i/btn/btn_donateCC_LG.gif)](https://www.paypal.me/metaneutrons)