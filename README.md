# Rubik's Cube in Mixed Reality

**Hold a real cube in front of a Meta Quest headset, and it is read face by face and rebuilt as a digital cube.**

[![Watch the demo](https://i.ytimg.com/vi/PXdiEkC78ZI/hqdefault.jpg)](https://www.youtube.com/watch?v=PXdiEkC78ZI)

*Click to watch the demo (34 seconds).*

## How it works

1. The headset's passthrough camera streams images of the cube.
2. A pretrained detection model, hosted with Roboflow Inference, finds the coloured stickers.
3. The detections are sorted into a 3 x 3 grid by their position in the image.
4. The digital cube takes on the detected colours.
5. Each face is saved under the colour of its centre sticker. A button turns the digital cube to the next one.

## The code

| File | What it does |
|---|---|
| `Scripts/RubiksTracker.cs` | Maps detections to the 3 x 3 grid, colours the digital cube and saves each face |
| `Scripts/FaceRotator.cs` | Turns the digital cube to the next face |
| `Scripts/RubiksDetectionOverlay.cs` | Shows the detected stickers for debugging |
| `Scripts/RotateTowardsUser.cs` | Keeps panels in front of the user and facing them |

This repository contains my own scripts, not a complete Unity project. The camera and API side is in the [RubiksAdaptation branch](https://github.com/Dionysos199/MetaPCARoboflow/tree/RubiksAdaptation) of my fork.

## Status

Work in progress. Scanning works. A solver that guides you through the moves is the next step.

## Built with

Unity 6, C#, Meta Quest Passthrough Camera API, Roboflow

## Credits

Built on [MetaPCARoboflow](https://github.com/nigelhartman/MetaPCARoboflow) by Nigel Hartman, which connects the Quest camera to Roboflow.
