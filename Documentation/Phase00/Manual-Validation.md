# Manual validation / resume Phase 00

Phase 00 remains PARTIAL PASS. Do not begin Phase 01.

1. Save any open Editor work; accept Input System restart if prompted, or close and reopen this same project with Unity 2022.3.62f2. Source uses Input System only. Let imports finish and reconnect Unity MCP.
2. Check Console for compilation errors/warnings and repeat UDP 56778 audit if warning recurs. Confirm VS Code solution generation and debugger attach. Do not create test assemblies just to silence test discovery.
3. Switch active build platform to Android. In XR Plug-in Management enable OpenXR for Android and initialization on startup. Enable Meta Quest Support and Oculus Touch Controller Profile. Choose single-pass instanced stereo. Do not enable a competing provider.
4. Run XR Project Validation for Android; resolve applicable errors and document warnings, including package-specific Vulkan requirements. Review minimum API 29 / target API 34 against installed tools and intended deployment.
5. Reopen both scenes; verify Camera/Directional Light only, Main first enabled build scene, original SampleScene retained. Confirm Quest URP renders, 4x MSAA, no post processing, HDR off, shadows off, renderer features empty and quality overrides assigned. Confirm Force Text and Visible Meta Files.
6. Build a development APK with IL2CPP ARM64 and record result. Installation, controller recognition, stereo and 72 FPS profiling require a physical Quest 2; navigation testing belongs to Phase 01.
7. Update report, commit validated settings and create/verify another timestamped external source backup before declaring PASS.

Current archive includes source and Git, not generated Library/Temp/Logs/Builds. Keep an additional off-device copy for protection against disk loss.
