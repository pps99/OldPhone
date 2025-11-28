# OldPhone

This project implements an `OldPhone` method that converts
keypad input from an old mobile phone into text.

## Problem

Each number key represents multiple letters. Pressing the same key
multiple times cycles through its letters.  
Example: `2` → A, `22` → B, `222` → C.

Special keys:
- `*` = backspace (delete last output character)
- `#` = send (end of input)
- space (` `) = pause between characters (needed when using same key)

Examples:
- `33#` → `E`
- `227*#` → `B`
- `4433555 555666#` → `HELLO`
- `8 88777444666*664#` → `TURING`

## Project Structure

- `Phone.cs` – main implementation
- `Program.cs` – test program
- `README.md` – documentation

## AI Prompt

This solution was created with assistance from ChatGPT. 
https://chatgpt.com/share/6929542c-b620-8001-9175-e29da4d30d1a

## How to Run

```bash
dotnet run
