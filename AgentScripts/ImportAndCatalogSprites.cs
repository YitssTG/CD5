using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using CyberDefense.UI;

public static class ImportAndCatalogSprites
{
    private static readonly string[] SlicedPrefixes =
    {
        "su_panel_", "su_card_", "su_pill_", "st_panel_", "st_frame_", "nr_frame_", "nr_panel_",
        "cr_bar_frame", "cr_frame_tile"
    };

    public static string Run()
    {
        string[] subFolders =
        {
            "Assets/Art/Minigames/SignalTrace",
            "Assets/Art/Minigames/NetworkRouting",
            "Assets/Art/Minigames/CircuitRepair",
            "Assets/Art/Minigames/SharedUI"
        };

        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

        int configured = 0;
        int alphaOk = 0;
        int alphaWarn = 0;

        foreach (string folder in subFolders)
        {
            if (!Directory.Exists(folder)) continue;
            foreach (string file in Directory.GetFiles(folder, "*.png", SearchOption.TopDirectoryOnly))
            {
                string assetPath = file.Replace('\\', '/');
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null) continue;

                bool changed = false;
                if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; changed = true; }
                if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; changed = true; }
                if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
                if (!importer.alphaIsTransparency) { importer.alphaIsTransparency = true; changed = true; }
                if (importer.filterMode != FilterMode.Bilinear) { importer.filterMode = FilterMode.Bilinear; changed = true; }
                if (importer.textureCompression != TextureImporterCompression.Uncompressed) { importer.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }
                if (importer.wrapMode != TextureWrapMode.Clamp) { importer.wrapMode = TextureWrapMode.Clamp; changed = true; }

                string fileName = Path.GetFileNameWithoutExtension(assetPath);
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                if (settings.spriteAlignment != (int)SpriteAlignment.Center || settings.spritePivot != new Vector2(0.5f, 0.5f))
                {
                    settings.spriteAlignment = (int)SpriteAlignment.Center;
                    settings.spritePivot = new Vector2(0.5f, 0.5f);
                    importer.SetTextureSettings(settings);
                    changed = true;
                }

                // Configure 9-slice borders for panel/card/frame sprites
                bool isSliced = false;
                foreach (string prefix in SlicedPrefixes)
                {
                    if (fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) { isSliced = true; break; }
                }
                if (isSliced && importer.spriteBorder == Vector4.zero)
                {
                    importer.spriteBorder = new Vector4(16, 16, 16, 16);
                    changed = true;
                }

                if (changed) importer.SaveAndReimport();
                configured++;

                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                if (tex != null && tex.width > 0 && tex.height > 0) alphaOk++;
                else alphaWarn++;
            }
        }

        // Build or update MinigameArtCatalog.asset
        if (!Directory.Exists("Assets/Resources")) Directory.CreateDirectory("Assets/Resources");
        const string catalogPath = "Assets/Resources/MinigameArtCatalog.asset";
        var catalog = AssetDatabase.LoadAssetAtPath<MinigameArtCatalog>(catalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<MinigameArtCatalog>();
            AssetDatabase.CreateAsset(catalog, catalogPath);
        }

        Sprite Load(string sub, string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Minigames/{sub}/{name}.png");

        // SharedUI
        catalog.panelGreen = Load("SharedUI", "su_panel_green");
        catalog.panelCyan = Load("SharedUI", "su_panel_cyan");
        catalog.panelTechA = Load("SharedUI", "su_panel_tech_a");
        catalog.panelTechB = Load("SharedUI", "su_panel_tech_b");
        catalog.cardGreen = Load("SharedUI", "su_card_green");
        catalog.cardCyan = Load("SharedUI", "su_card_cyan");
        catalog.cardSlate = Load("SharedUI", "su_card_slate");
        catalog.cardAmber = Load("SharedUI", "su_card_amber");
        catalog.cardRed = Load("SharedUI", "su_card_red");
        catalog.pillGreen = Load("SharedUI", "su_pill_frame_green");
        catalog.pillCyan = Load("SharedUI", "su_pill_frame_cyan");
        catalog.pillSlate = Load("SharedUI", "su_pill_frame_slate");
        catalog.headerLine = Load("SharedUI", "su_header_line");
        catalog.cornerTl = Load("SharedUI", "su_corner_tl_a");
        catalog.cornerBl = Load("SharedUI", "su_corner_bl_a");
        catalog.reticleCross = Load("SharedUI", "su_reticle_cross");
        catalog.reticleRing = Load("SharedUI", "su_reticle_ring");
        catalog.pulseRingGreen = Load("SharedUI", "su_pulse_ring_green");
        catalog.glowGreen = Load("SharedUI", "su_glow_green");
        catalog.burstRing = Load("SharedUI", "su_burst_ring");
        catalog.burstStar = Load("SharedUI", "su_burst_star");
        catalog.burstOkGreen = Load("SharedUI", "su_burst_ok_green");
        catalog.burstErrRed = Load("SharedUI", "su_burst_err_red");
        catalog.streakCyan = Load("SharedUI", "su_streak_cyan");
        catalog.streakGreen = Load("SharedUI", "su_streak_green_glow");
        catalog.streakAmber = Load("SharedUI", "su_streak_amber_glow");
        catalog.texScanGreen = Load("SharedUI", "su_tex_scan_green");
        catalog.texScanCyan = Load("SharedUI", "su_tex_scan_cyan");
        catalog.texScanBlue = Load("SharedUI", "su_tex_scan_blue");
        catalog.texDotsBright = Load("SharedUI", "su_tex_dots_bright");
        catalog.texDotsSubtle = Load("SharedUI", "su_tex_dots_subtle");
        catalog.texPlus = Load("SharedUI", "su_tex_plus");
        catalog.texStripes = Load("SharedUI", "su_tex_stripes");
        catalog.iconChip = Load("SharedUI", "su_icon_chip");
        catalog.iconFolder = Load("SharedUI", "su_icon_folder");
        catalog.iconDocument = Load("SharedUI", "su_icon_document");
        catalog.iconDatabase = Load("SharedUI", "su_icon_database");
        catalog.iconSignal = Load("SharedUI", "su_icon_signal");
        catalog.iconWifi = Load("SharedUI", "su_icon_wifi");
        catalog.iconGlobe = Load("SharedUI", "su_icon_globe");
        catalog.iconNetwork = Load("SharedUI", "su_icon_network");
        catalog.iconCode = Load("SharedUI", "su_icon_code");
        catalog.iconShield = Load("SharedUI", "su_icon_shield");
        catalog.iconKey = Load("SharedUI", "su_icon_key");
        catalog.iconOkCircle = Load("SharedUI", "su_icon_ok_circle");
        catalog.iconOkHex = Load("SharedUI", "su_icon_ok_hex");
        catalog.iconWarnAmber = Load("SharedUI", "su_icon_warn_amber_a");
        catalog.iconWarnRed = Load("SharedUI", "su_icon_warn_red");
        catalog.iconRefresh = Load("SharedUI", "su_icon_refresh");
        catalog.spinner01 = Load("SharedUI", "su_spinner_01");
        catalog.spinner02 = Load("SharedUI", "su_spinner_02");

        // SignalTrace
        catalog.stPortStart = Load("SignalTrace", "st_port_start_a");
        catalog.stPortStartRing = Load("SignalTrace", "st_port_start_ring");
        catalog.stPortGoal = Load("SignalTrace", "st_port_goal_a");
        catalog.stPortGoalRing = Load("SignalTrace", "st_port_goal_ring");
        catalog.stSignalHeads = new[]
        {
            Load("SignalTrace", "st_signal_head_01"),
            Load("SignalTrace", "st_signal_head_02"),
            Load("SignalTrace", "st_signal_head_03"),
            Load("SignalTrace", "st_signal_head_04"),
            Load("SignalTrace", "st_signal_head_05"),
            Load("SignalTrace", "st_signal_head_06")
        };
        catalog.stNodeDiamonds = new[]
        {
            Load("SignalTrace", "st_node_diamond_01"),
            Load("SignalTrace", "st_node_diamond_02"),
            Load("SignalTrace", "st_node_diamond_03"),
            Load("SignalTrace", "st_node_diamond_04")
        };
        catalog.stTraceBar = Load("SignalTrace", "st_trace_bar");
        catalog.stTraceStraight = Load("SignalTrace", "st_trace_straight");
        catalog.stTraceCorner = Load("SignalTrace", "st_trace_corner");
        catalog.stTraceTJunc = Load("SignalTrace", "st_trace_tjunc");
        catalog.stTraceCross = Load("SignalTrace", "st_trace_cross");
        catalog.stSparks = new[]
        {
            Load("SignalTrace", "st_spark_01"),
            Load("SignalTrace", "st_spark_02"),
            Load("SignalTrace", "st_spark_03"),
            Load("SignalTrace", "st_spark_04")
        };
        catalog.stPulses = new[]
        {
            Load("SignalTrace", "st_pulse_01"),
            Load("SignalTrace", "st_pulse_02"),
            Load("SignalTrace", "st_pulse_03"),
            Load("SignalTrace", "st_pulse_04"),
            Load("SignalTrace", "st_pulse_05"),
            Load("SignalTrace", "st_pulse_06")
        };
        catalog.stWarnYellow = Load("SignalTrace", "st_warn_yellow_01");
        catalog.stWarnRed = Load("SignalTrace", "st_warn_red");
        catalog.stIconOk = Load("SignalTrace", "st_icon_ok_green");
        catalog.stIconError = Load("SignalTrace", "st_icon_error_red");
        catalog.stBarStriped = Load("SignalTrace", "st_bar_striped");
        catalog.stBarEq = Load("SignalTrace", "st_bar_eq");
        catalog.stFrameHeader = Load("SignalTrace", "st_frame_header");
        catalog.stPanelDark = Load("SignalTrace", "st_panel_dark");
        catalog.stPanelDots = Load("SignalTrace", "st_panel_dots");
        catalog.stKeyW = Load("SignalTrace", "st_key_w");
        catalog.stKeyA = Load("SignalTrace", "st_key_a");
        catalog.stKeyS = Load("SignalTrace", "st_key_s");
        catalog.stKeyD = Load("SignalTrace", "st_key_d");
        catalog.stKeyUp = Load("SignalTrace", "st_key_up");
        catalog.stKeyLeft = Load("SignalTrace", "st_key_left");
        catalog.stKeyDown = Load("SignalTrace", "st_key_down");
        catalog.stKeyRight = Load("SignalTrace", "st_key_right");

        // NetworkRouting
        catalog.nrFrameBlank = Load("NetworkRouting", "nr_frame_blank");
        catalog.nrPanelGrid = Load("NetworkRouting", "nr_panel_grid");
        catalog.nrPanelScan = Load("NetworkRouting", "nr_panel_scan");
        catalog.nrHeaderEq = Load("NetworkRouting", "nr_header_eq");
        catalog.nrHeaderStripes = Load("NetworkRouting", "nr_header_stripes");
        catalog.nrRailLeft = Load("NetworkRouting", "nr_rail_left");
        catalog.nrRailRight = Load("NetworkRouting", "nr_rail_right");
        catalog.nrPortGray = Load("NetworkRouting", "nr_port_ring_gray");
        catalog.nrPortCyan = Load("NetworkRouting", "nr_port_ring_cyan");
        catalog.nrPortGreen = Load("NetworkRouting", "nr_port_ring_green");
        catalog.nrPortRed = Load("NetworkRouting", "nr_port_ring_red");
        catalog.nrPortDotCyan = Load("NetworkRouting", "nr_port_dot_cyan");
        catalog.nrPortDotGreen = Load("NetworkRouting", "nr_port_dot_green");
        catalog.nrPortDotRed = Load("NetworkRouting", "nr_port_dot_red");
        catalog.nrLockGray = Load("NetworkRouting", "nr_lock_gray");
        catalog.nrLockCyan = Load("NetworkRouting", "nr_lock_cyan");
        catalog.nrLockGreen = Load("NetworkRouting", "nr_lock_green");
        catalog.nrLockAmber = Load("NetworkRouting", "nr_lock_amber");
        catalog.nrPlugGray = Load("NetworkRouting", "nr_plug_gray");
        catalog.nrPlugCyan = Load("NetworkRouting", "nr_plug_cyan");
        catalog.nrPlugGreen = Load("NetworkRouting", "nr_plug_green");
        catalog.nrPlugRed = Load("NetworkRouting", "nr_plug_red");
        catalog.nrPlugAmber = Load("NetworkRouting", "nr_plug_amber");
        catalog.nrNodeDotGray = Load("NetworkRouting", "nr_node_dot_gray");
        catalog.nrNodeDotCyan = Load("NetworkRouting", "nr_node_dot_cyan");
        catalog.nrNodeDotGreen = Load("NetworkRouting", "nr_node_dot_green");
        catalog.nrNodeDotRed = Load("NetworkRouting", "nr_node_dot_red");
        catalog.nrNodeDotAmber = Load("NetworkRouting", "nr_node_dot_amber");
        catalog.nrIconServer = Load("NetworkRouting", "nr_icon_server");
        catalog.nrIconNetwork = Load("NetworkRouting", "nr_icon_network");
        catalog.nrIconGlobe = Load("NetworkRouting", "nr_icon_globe");
        catalog.nrIconDb = Load("NetworkRouting", "nr_icon_db");
        catalog.nrIconShieldOk = Load("NetworkRouting", "nr_icon_shield_ok");
        catalog.nrIconShieldErr = Load("NetworkRouting", "nr_icon_shield_err");
        catalog.nrReticleCyan = Load("NetworkRouting", "nr_reticle_cyan");
        catalog.nrReticleGreen = Load("NetworkRouting", "nr_reticle_green_a");
        catalog.nrReticleAmber = Load("NetworkRouting", "nr_reticle_amber");
        catalog.nrReticleRed = Load("NetworkRouting", "nr_reticle_red");
        catalog.nrRippleGreen = Load("NetworkRouting", "nr_ripple_green");
        catalog.nrGlowCyan = Load("NetworkRouting", "nr_glow_cyan");
        catalog.nrGlowGreen = Load("NetworkRouting", "nr_glow_green");
        catalog.nrGlowAmber = Load("NetworkRouting", "nr_glow_amber");
        catalog.nrGlowRed = Load("NetworkRouting", "nr_glow_red");
        catalog.nrSparkStar = Load("NetworkRouting", "nr_spark_star");
        catalog.nrBarStripes = Load("NetworkRouting", "nr_bar_stripes");

        // CircuitRepair 7x7
        string[] shapes = { "straight", "corner", "tjunc", "cross", "terminal", "source", "dest" };
        string[] states = { "off", "selected", "energized", "connected", "error", "cracked", "overload" };
        catalog.crTiles = new Sprite[49];
        for (int s = 0; s < 7; s++)
            for (int st = 0; st < 7; st++)
                catalog.crTiles[s * 7 + st] = Load("CircuitRepair", $"cr_tile_{shapes[s]}_{states[st]}");
        catalog.crBadges = new Sprite[7];
        for (int s = 0; s < 7; s++)
            catalog.crBadges[s] = Load("CircuitRepair", $"cr_badge_{shapes[s]}");

        catalog.crIconRotate = Load("CircuitRepair", "cr_icon_rotate_cw_a");
        catalog.crWarnAmber = Load("CircuitRepair", "cr_warn_amber");
        catalog.crWarnRed = Load("CircuitRepair", "cr_warn_red");
        catalog.crOpenEndCyan = Load("CircuitRepair", "cr_open_end_cyan");
        catalog.crOpenEndRed = Load("CircuitRepair", "cr_open_end_red");
        catalog.crIconCheckGreen = Load("CircuitRepair", "cr_icon_check_green");
        catalog.crIconLaurelGreen = Load("CircuitRepair", "cr_icon_laurel_green");
        catalog.crFrameCyan = Load("CircuitRepair", "cr_frame_tile_cyan");
        catalog.crFrameCornersCyan = Load("CircuitRepair", "cr_frame_tile_corners_cyan");
        catalog.crFrameDashed = Load("CircuitRepair", "cr_frame_tile_dashed");
        catalog.crFrameGreen = Load("CircuitRepair", "cr_frame_tile_green");
        catalog.crFrameRed = Load("CircuitRepair", "cr_frame_tile_red");
        catalog.crFrameAmber = Load("CircuitRepair", "cr_frame_tile_amber");
        catalog.crRingCyan = Load("CircuitRepair", "cr_ring_cyan");
        catalog.crRingGreen = Load("CircuitRepair", "cr_ring_green");
        catalog.crRingRed = Load("CircuitRepair", "cr_ring_red");
        catalog.crRingAmber = Load("CircuitRepair", "cr_ring_amber");
        catalog.crFxPulseArrow = Load("CircuitRepair", "cr_fx_pulse_arrow");
        catalog.crFxChevrons = Load("CircuitRepair", "cr_fx_chevrons");
        catalog.crFxBeam = Load("CircuitRepair", "cr_fx_beam");
        catalog.crFxLightning = Load("CircuitRepair", "cr_fx_lightning");
        catalog.crBarFrame = Load("CircuitRepair", "cr_bar_frame_a");
        catalog.crBarSegments = Load("CircuitRepair", "cr_bar_segments");
        catalog.crBarFillCyan = Load("CircuitRepair", "cr_bar_fill_cyan");

        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();

        return $"configured={configured}; alphaOk={alphaOk}; alphaWarn={alphaWarn}; catalog=OK";
    }
}
