using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using MelonLoader;

namespace CloneHeroMod
{
    // Un porcentaje para cada efecto de sonido del juego, con su barra en
    // Settings > Audio.
    //
    // El juego carga sus efectos una vez (StreamingAssets, un archivo por
    // efecto) en una tabla estatica: SoundEffects.s_0, un array de structs
    // { string path; float volume; int sample; int maxPlays }. Cada efecto
    // trae su propio volumen de serie (star_deployed 0.2, bad_note 0.5...) y
    // al sonar el juego lo lee de la tabla y lo multiplica por el volumen de
    // efectos y el Master:
    //     BassAudioManager.m36: volumen = ajuste * entrada.volume * p3
    // Asi que basta con reescribir ese campo de la tabla: original x
    // porcentaje. El original se guarda la primera vez que se ve la tabla, para
    // no ir multiplicando sobre lo ya cambiado.
    //
    // Si el juego rehace la tabla (cambio de dispositivo de audio), el array es
    // otro: se detecta por el puntero y se vuelve a aplicar.
    //
    // La bateria freestyle va aparte (otras listas) y por ahora no se toca.
    public static class VolumenEfectos
    {
        private sealed class Grupo
        {
            public readonly string Nombre;
            public readonly string Clave;
            public readonly string[] Archivos;
            public FilaDeslizador Fila;

            public Grupo(string nombre, string clave, params string[] archivos)
            {
                Nombre = nombre;
                Clave = clave;
                Archivos = archivos;
            }
        }

        // Los nombres de fila no pueden empezar uno como otro: la fila abierta
        // se reconoce por el principio del texto.
        private static readonly Grupo[] grupos =
        {
            new Grupo("Song Start SFX Volume", "sfx_volume_song_start", "notes_ripple_up_01"),
            new Grupo("Star Power Gained SFX Volume", "sfx_volume_star_power_gained", "sp_awarded"),
            new Grupo("Star Power Ready SFX Volume", "sfx_volume_star_power_ready", "star_available"),
            new Grupo("Star Power Activate SFX Volume", "sfx_volume_star_power_activate", "star_deployed"),
            new Grupo("Star Power End SFX Volume", "sfx_volume_star_power_end", "star_release"),
            new Grupo("Miss Note SFX Volume", "sfx_volume_miss_note",
                      "bad_note1", "bad_note2", "bad_note3", "bad_note4", "bad_note5"),
            new Grupo("Lose Multiplier SFX Volume", "sfx_volume_lose_multiplier", "ui_lose_multiplier"),
            new Grupo("Ghost Decrease SFX Volume", "sfx_volume_ghost_decrease", "ghost_decrease"),
            new Grupo("Highway Rewind SFX Volume", "sfx_volume_highway_rewind", "ui_rewind_highway_sound"),
            new Grupo("Song Fail SFX Volume", "sfx_volume_song_fail", "gh3_sudden_death"),
            new Grupo("Menu Scroll SFX Volume", "sfx_volume_menu_scroll", "UIScrollUp", "UIScrollDown"),
            new Grupo("Menu Confirm SFX Volume", "sfx_volume_menu_confirm", "UIConfirm"),
            new Grupo("Menu Back SFX Volume", "sfx_volume_menu_back", "UICancel"),
        };

        // Nombres reales (Nativo): la clase SoundEffects y su tabla.
        private const string ClaseEfectos = "ʹˁʾʼʼʹʸʹʿʺʽ";
        private const string CampoTabla = "ʽʸʶʿʴʾʷˀʲˀʿ";

        // Il2CppArray: klass, monitor, bounds, max_length; luego los elementos.
        private static readonly int Cabecera = 4 * IntPtr.Size;
        private const int OffVolumen = 0x8;     // tras string path
        private const int OffSample = 0xC;

        private static System.Reflection.PropertyInfo tabla;
        private static bool resuelto;
        private static bool avisado;

        private static IntPtr vista = IntPtr.Zero;
        private static int sampleVisto;
        private static bool pendiente = true;
        private static int fotogramas;

        // ruta del archivo -> volumen de serie del juego
        private static readonly Dictionary<string, float> originales =
            new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);

        static VolumenEfectos()
        {
            for (int i = 0; i < grupos.Length; i++)
            {
                Grupo g = grupos[i];
                g.Fila = new FilaDeslizador(g.Nombre, 0, 100, 5, 100,
                    () => Ajustes.VolumenEfecto(g.Clave) * 100f,
                    v =>
                    {
                        Ajustes.GuardarVolumenEfecto(g.Clave, v / 100f);
                        pendiente = true;
                        Aplicar();
                    },
                    v => ((int)Math.Round(v)).ToString() + "%");
            }
        }

        // En el prefix de OnEnable de Settings > Audio.
        public static void Anadir(object menu)
        {
            for (int i = 0; i < grupos.Length; i++)
            {
                grupos[i].Fila.Anadir(menu);
            }
        }

        // Cada fotograma con Settings > Audio abierto.
        public static void TickMenu(object menu)
        {
            for (int i = 0; i < grupos.Length; i++)
            {
                grupos[i].Fila.Tick(menu);
            }
        }

        // Cada fotograma de menu: cada segundo o asi, mira si la tabla es otra.
        public static void Tick()
        {
            if (!pendiente && ++fotogramas < 60)
            {
                return;
            }
            fotogramas = 0;
            Aplicar();
        }

        private static void Aplicar()
        {
            try
            {
                IntPtr arr = Tabla();
                if (arr == IntPtr.Zero)
                {
                    return;
                }
                long n = Marshal.ReadInt64(arr, 3 * IntPtr.Size);
                if (n <= 0 || n > 256)
                {
                    return;
                }
                int paso = (int)Il2CppInterop.Runtime.IL2CPP.il2cpp_array_element_size(
                    Il2CppInterop.Runtime.IL2CPP.il2cpp_object_get_class(arr));
                if (paso < 0x14)
                {
                    return;
                }
                int sample0 = Marshal.ReadInt32(arr, Cabecera + OffSample);
                bool nueva = arr != vista || sample0 != sampleVisto;
                if (!nueva && !pendiente)
                {
                    return;
                }
                if (nueva)
                {
                    // Tabla recien hecha por el juego: sus valores son los de serie.
                    originales.Clear();
                }
                for (int i = 0; i < n; i++)
                {
                    int off = Cabecera + i * paso;
                    IntPtr ps = Marshal.ReadIntPtr(arr, off);
                    if (ps == IntPtr.Zero)
                    {
                        continue;
                    }
                    string ruta = Il2CppInterop.Runtime.IL2CPP.Il2CppStringToManaged(ps);
                    if (string.IsNullOrEmpty(ruta))
                    {
                        continue;
                    }
                    Grupo g = GrupoDe(ruta);
                    if (g == null)
                    {
                        continue;
                    }
                    float original;
                    if (!originales.TryGetValue(ruta, out original))
                    {
                        original = BitConverter.Int32BitsToSingle(Marshal.ReadInt32(arr, off + OffVolumen));
                        originales[ruta] = original;
                    }
                    float v = original * Ajustes.VolumenEfecto(g.Clave);
                    Marshal.WriteInt32(arr, off + OffVolumen, BitConverter.SingleToInt32Bits(v));
                }
                vista = arr;
                sampleVisto = sample0;
                pendiente = false;
            }
            catch (Exception ex)
            {
                if (!avisado)
                {
                    avisado = true;
                    MelonLogger.Warning("[Efectos] " + ex.Message);
                }
            }
        }

        private static Grupo GrupoDe(string ruta)
        {
            for (int i = 0; i < grupos.Length; i++)
            {
                string[] a = grupos[i].Archivos;
                for (int j = 0; j < a.Length; j++)
                {
                    if (string.Equals(a[j], ruta, StringComparison.OrdinalIgnoreCase))
                    {
                        return grupos[i];
                    }
                }
            }
            return null;
        }

        private static IntPtr Tabla()
        {
            if (!resuelto)
            {
                resuelto = true;
                Type t = Ofuscado.Tipo(ClaseEfectos);
                if (t != null)
                {
                    tabla = Nativo.Campo(t, CampoTabla);
                }
                if (tabla == null)
                {
                    MelonLogger.Warning("[Efectos] tabla de efectos no localizada");
                }
            }
            if (tabla == null)
            {
                return IntPtr.Zero;
            }
            var o = tabla.GetValue(null) as Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase;
            return o == null ? IntPtr.Zero : o.Pointer;
        }
    }
}
