# Sony Bravia Logic Node for Gira X1

[![Build](https://github.com/lexICT/X1-Node-SonyBravia/actions/workflows/build.yml/badge.svg)](https://github.com/lexICT/X1-Node-SonyBravia/actions/workflows/build.yml)
[![Release](https://img.shields.io/github/v/release/lexICT/X1-Node-SonyBravia)](https://github.com/lexICT/X1-Node-SonyBravia/releases)
[![License](https://img.shields.io/github/license/lexICT/X1-Node-SonyBravia)](LICENSE)

Logic Node for the [Gira X1 Smart Home Server](https://www.gira.de/produkte/smart-home/gira-x1) to control Sony Bravia Android TVs.

## Overview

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


## Installation

1. Download the latest release from [Releases](https://github.com/lexICT/X1-Node-SonyBravia/releases)
2. Upload the `.zip` file to your Gira X1 via the web interface:
   - Navigate to: Configuration → Logic → Logic Nodes
   - Click "Install Logic Node"
   - Select the downloaded `.zip` file
3. The Sony Bravia TV node will appear in your logic editor

## Configuration

## Development

### Building locally

Requirements:
- Visual Studio 2019+ or Rider
- .NET Framework 4.5
- Mono (for macOS/Linux)

```bash
# Restore packages
msbuild lexict.logic.sln /t:Restore

# Build
msbuild lexict.logic.sln /p:Configuration=Release

# Create package (requires Mono on macOS/Linux)
mono LogicNodesSDK/LogicNodeTool.exe create "lexict_de.logic.Bravia/bin/Release/" "Output/"
```

### Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the GNU Lesser General Public License v3.0 - see the [LICENSE](LICENSE) file for details.

## Author

Fabian Schmieder - [lexICT GmbH](https://lexict.de)

## Acknowledgments

- Sony Bravia REST API documentation
- Gira X1 Logic Nodes SDK