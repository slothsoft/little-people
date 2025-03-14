
Post Build Action to Copy DLL into Unity Project:

    <Target Name="PostBuild" AfterTargets="PostBuildEvent">
        <Exec Command="xcopy /y $(ProjectDir)$(OutDir)$(TargetFileName) $(SolutionDir)LP.Game\Library\LP\"/>
    </Target>