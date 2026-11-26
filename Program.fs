// For more information see https://aka.ms/fsharp-console-apps
open System 
open System.IO
open System.Diagnostics

let name = "DiffFossil"
let version = "Version 0.1.0"
let description = "Git Repository Analysis Tool"
let seperator = String.replicate 20 "="

let showBanner = 
    printfn "%s\n%s\n%s\n%s\n%s\n" seperator name version seperator description

let read_repository_path () = 
    printf "Enter repository path: " 
    let path = Console.ReadLine()
    printfn "Selected repository:\n%s" path
    path

let validate_repository_path (path: string) : bool =
    if String.IsNullOrWhiteSpace(path) then
        false
    elif Directory.Exists(path) then
        true
    else
        false

let value = read_repository_path ()

if validate_repository_path value then
    printfn "yo"
else
    printfn "hi"

let check_git_version () =  
    try
        let info = ProcessStartInfo (
            FileName = "git",
            Arguments = "--version",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        )
        use proc = Process.Start(info)

        let stdout = proc.StandardOutput.ReadToEnd()

        proc.WaitForExit()

        (proc.ExitCode, stdout)

    with  
    | ex -> (-1, ex.Message)