using System;
using System.Linq;
using System.Reflection;
using BepInEx;
using UnityEngine;

namespace SilksongUltimate
{
    [BepInPlugin("laky.silksong.ultimate", "Silksong Ultimate Mod", "0.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        private bool _menuOpen;
        private Rect _window = new Rect(80f, 80f, 560f, 390f);
        private int _tab;
        private string _status = "Plugin cargado. Pulsa F4 para abrir.";
        private bool _didScan;

        private readonly string[] _tabs =
        {
            "Jugador", "Combate", "Rosarios", "TPA"
        };

        private void Awake()
        {
            Logger.LogInfo("Silksong Ultimate Mod 0.1.0 cargado.");
        }

        private void Start()
        {
            ScanGameTypes();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F4))
            {
                _menuOpen = !_menuOpen;
            }
        }

        private void OnGUI()
        {
            if (!_menuOpen)
                return;

            _window = GUI.Window(87341, _window, DrawWindow, "SILKSONG ULTIMATE MOD");
        }

        private void DrawWindow(int id)
        {
            GUILayout.BeginVertical();

            GUILayout.Label("Versión 0.1.0  |  Loader: BepInEx 5");
            GUILayout.Space(8f);

            GUILayout.BeginHorizontal();
            for (int i = 0; i < _tabs.Length; i++)
            {
                if (GUILayout.Toggle(_tab == i, _tabs[i], GUI.skin.button, GUILayout.Height(30f)))
                    _tab = i;
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            switch (_tab)
            {
                case 0: DrawPlayerTab(); break;
                case 1: DrawCombatTab(); break;
                case 2: DrawRosaryTab(); break;
                case 3: DrawTeleportTab(); break;
            }

            GUILayout.FlexibleSpace();
            GUILayout.Label("Estado: " + _status);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Revisar clases del juego"))
            {
                ScanGameTypes();
                _status = "Diagnóstico escrito en BepInEx/LogOutput.log.";
            }
            if (GUILayout.Button("Cerrar"))
                _menuOpen = false;
            GUILayout.EndHorizontal();

            GUILayout.EndVertical();
            GUI.DragWindow(new Rect(0f, 0f, 10000f, 28f));
        }

        private void DrawPlayerTab()
        {
            GUILayout.Label("JUGADOR");
            GUILayout.Label("Curar 1 máscara: pendiente de conectar al sistema de vida.");
            GUILayout.Label("Vida infinita: pendiente de identificar el controlador del jugador.");
            GUILayout.Label("Estas opciones todavía no modifican tu partida.");
        }

        private void DrawCombatTab()
        {
            GUILayout.Label("COMBATE");
            GUILayout.Label("Multiplicador de daño: pendiente de identificar el cálculo de daño.");
            GUILayout.Label("Valores previstos: x2, x5, x10, x100 y personalizado.");
        }

        private void DrawRosaryTab()
        {
            GUILayout.Label("ROSARIOS");
            GUILayout.Label("Añadir rosarios y establecer cantidad: pendiente.");
            GUILayout.Label("Primero se identificará el sistema de inventario de esta versión.");
        }

        private void DrawTeleportTab()
        {
            GUILayout.Label("TPA - MAPA DE PHARLOOM");
            GUILayout.Label("Selector de destinos: pendiente de identificar escenas, puntos de entrada y condiciones.");
            GUILayout.Label("No se teletransportará a coordenadas inventadas.");
        }

        private void ScanGameTypes()
        {
            if (_didScan)
                return;

            _didScan = true;
            string[] terms = { "PlayerData", "Player", "Hero", "Health", "Rosary", "Currency", "Geo" };

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    types = ex.Types.Where(t => t != null).ToArray();
                }
                catch
                {
                    continue;
                }

                foreach (Type type in types)
                {
                    string name = type.FullName ?? type.Name;
                    if (terms.Any(term => name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0))
                        Logger.LogInfo("[TypeScan] " + name);
                }
            }
        }
    }
}
