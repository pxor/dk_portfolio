{
  description = "DK Portfolio — Clothes Designer Portfolio (Blazor + EF Core + SQLite)";

  inputs = {
    nixpkgs.url = "github:NixOS/nixpkgs/nixos-unstable";
    flake-utils.url = "github:numtide/flake-utils";
  };

  outputs = { self, nixpkgs, flake-utils }:
    flake-utils.lib.eachDefaultSystem (system:
      let
        pkgs = nixpkgs.legacyPackages.${system};
      in {
        devShells.default = pkgs.mkShell {
          buildInputs = with pkgs; [
            dotnet-sdk_9
            sqlite
            git
          ];

          shellHook = ''
            export DOTNET_ROOT="${pkgs.dotnet-sdk_9}"
            export DOTNET_CLI_TELEMETRY_OPTOUT=1
            export ASPNETCORE_ENVIRONMENT=Development
            export PATH="$HOME/.dotnet/tools:$PATH"

            echo ""
            echo "DK Portfolio dev environment ready"
            echo "  dotnet $(dotnet --version)"
            echo ""
            echo "Commands:"
            echo "  dotnet run --project src/DKPortfolio.Web   — start the dev server"
            echo "  dotnet ef migrations add <Name>            — create a new migration"
            echo "  dotnet ef database update                  — apply migrations"
            echo ""
          '';
        };
      }
    );
}
