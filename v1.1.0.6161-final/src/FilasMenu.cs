using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace CloneHeroMod
{
    // Utilidades para anadir filas a los menus de ajustes.
    //
    // Los campos de BaseMenu (menuStrings, textObjects, backgroundObjects,
    // textPositionDifference) NO estan ofuscados: se piden por nombre exacto,
    // subiendo por la jerarquia porque son protegidos de la clase base.
    //
    // Buscarlos por tipo es una trampa: BaseSettingMenu declara ademas
    // dropdowns (TextMeshProUGUI[]) y toggleImages (Image[]), que son los
    // widgets de valor de la derecha; al resolver por forma la fila nueva
    // acababa metida entre los dropdowns.
    public static class FilasMenu
    {
        // Quita el degradado del final de la lista.
        //
        // Lo que se ve tenue al final de un menu de ajustes no es transparencia
        // de las filas —su alfa es 1— sino una imagen de degradado superpuesta:
        // BaseSettingMenu.fadeImage.
        //
        // SettingsMenu tiene dos sprites para ella, fadeGradient y
        // noFadeGradient, y el primer intento fue cambiar uno por el otro.
        // No sirve: se llaman FadedSettingsMenuGradient y SettingsMenuGradient,
        // y AMBOS son degradados; el segundo solo desvanece menos. Lo que de
        // verdad quita el efecto es apagar la imagen.
        //
        // El juego reserva dos filas de holgura al final de cada contenedor
        // para que su ultima opcion no caiga en esa banda. Como nosotros
        // anadimos filas y se la comemos, la alternativa era agrandar el
        // contenedor; se intento tres veces y siempre acababa deformando las
        // filas, porque segun el momento cuelgan de una caja de alto fijo o
        // directamente del contenedor y ancladas en estiramiento. Apagar la
        // imagen no toca ni geometria ni anclajes.

        // Un aviso por menu, no uno global: con uno solo no se veia cual de
        // los cuatro submenus no habia quedado bien.
        private static readonly List<string> avisados = new List<string>();

        public static void QuitarDegradado(Il2Cpp.BaseSettingMenu menu)
        {
            if (menu == null)
            {
                return;
            }
            string clave;
            try { clave = menu.GetIl2CppType().Name; }
            catch (Exception) { clave = "?"; }
            bool avisar = !avisados.Contains(clave);

            try
            {
                int apagadas = Apagar(menu.fadeImage) ? 1 : 0;

                // Por si la imagen que se ve no es la que el menu declara:
                // cualquier otra que muestre uno de los dos degradados.
                Il2Cpp.SettingsMenu padre = menu.settingsMenu != null
                    ? menu.settingsMenu.TryCast<Il2Cpp.SettingsMenu>()
                    : null;
                if (padre != null)
                {
                    var imagenes = menu.GetComponentsInChildren<UnityEngine.UI.Image>(true);
                    for (int i = 0; i < imagenes.Length; i++)
                    {
                        var img = imagenes[i];
                        if (img == null || img.sprite == null)
                        {
                            continue;
                        }
                        if (img.sprite == padre.fadeGradient
                            || img.sprite == padre.noFadeGradient)
                        {
                            apagadas += Apagar(img) ? 1 : 0;
                        }
                    }
                }

                if (avisar)
                {
                    avisados.Add(clave);
                    MelonLogger.Msg("[Filas] degradado en " + clave + ": "
                        + apagadas.ToString() + " imagen(es) apagada(s)");
                }
            }
            catch (Exception ex)
            {
                if (avisar)
                {
                    avisados.Add(clave);
                    MelonLogger.Warning("[Filas] degradado en " + clave + ": " + ex.Message);
                }
            }
        }

        private static bool Apagar(UnityEngine.UI.Image img)
        {
            if (img == null || !img.enabled)
            {
                return false;
            }
            img.enabled = false;
            return true;
        }

        // Detector: que nuestras filas ensenen de verdad su texto.
        //
        // Nacio de un fallo que al principio no se pudo repetir: al entrar a
        // Settings > General nada mas cargar el juego, tres de nuestras filas
        // mostraban el texto de otra opcion y no se podia bajar hasta ellas. El
        // detector lo cazo a la primera:
        //
        //     fila 25: deberia decir 'Calculate Difficulty'
        //              y dice 'Remote Player Righty Flip'
        //
        // La causa esta explicada en Anadir. Se deja puesto porque es barato
        // —corre una vez por apertura de menu— y porque avisa en el log en vez
        // de dejar al jugador con un menu roto sin saber por que.
        //
        // SOLO se miran NUESTRAS filas. Las del juego no valen para esto: a
        // algunas les ensena un texto distinto del que tiene en menuStrings
        // ("Analytics Privacy Dialog" se ve como "ANALYTICS CONSENT DIALOG"),
        // asi que compararlas daba avisos falsos.
        public static void Comprobar(object menu, string etiqueta, string[] nuestras)
        {
            try
            {
                Il2CppStringArray filas = Opciones(menu);
                PropertyInfo p = Prop(menu.GetType(), "textObjects");
                object arr = p != null ? p.GetValue(menu) : null;
                if (filas == null || arr == null || nuestras == null)
                {
                    return;
                }
                PropertyInfo len = arr.GetType().GetProperty("Length");
                PropertyInfo idx = arr.GetType().GetProperty("Item");
                int n = (int)len.GetValue(arr);
                if (n < filas.Length)
                {
                    MelonLogger.Warning("[Filas] " + etiqueta + ": " + filas.Length.ToString()
                        + " textos pero solo " + n.ToString() + " filas fisicas");
                }
                for (int i = 0; i < n && i < filas.Length; i++)
                {
                    string esperado = filas[i];
                    if (string.IsNullOrEmpty(esperado) || !Nuestra(esperado, nuestras))
                    {
                        continue;
                    }
                    var t = idx.GetValue(arr, new object[] { i }) as Il2CppTMPro.TextMeshProUGUI;
                    string visto = t != null ? (t.text ?? "") : "(sin etiqueta)";
                    if (!string.Equals(esperado.Trim(), visto.Trim(),
                            StringComparison.OrdinalIgnoreCase))
                    {
                        MelonLogger.Warning("[Filas] " + etiqueta + " fila " + i.ToString()
                            + ": deberia decir '" + esperado + "' y dice '" + visto + "'");
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Filas] comprobar: " + ex.Message);
            }
        }

        private static bool Nuestra(string texto, string[] nuestras)
        {
            for (int i = 0; i < nuestras.Length; i++)
            {
                if (nuestras[i] != null
                    && texto.StartsWith(nuestras[i], StringComparison.Ordinal))
                {
                    return true;
                }
            }
            return false;
        }

        public static PropertyInfo Prop(Type t, string nombre)
        {
            BindingFlags f = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            Type actual = t;
            while (actual != null && actual != typeof(object))
            {
                PropertyInfo p = actual.GetProperty(nombre, f);
                if (p != null)
                {
                    return p;
                }
                actual = actual.BaseType;
            }
            return null;
        }

        public static Il2CppStringArray Opciones(object menu)
        {
            PropertyInfo p = Prop(menu.GetType(), "menuStrings");
            return p != null ? p.GetValue(menu) as Il2CppStringArray : null;
        }

        public static int IndiceDe(object menu, string prefijo)
        {
            Il2CppStringArray filas = Opciones(menu);
            if (filas == null)
            {
                return -1;
            }
            for (int i = 0; i < filas.Length; i++)
            {
                if (filas[i] != null && filas[i].StartsWith(prefijo, StringComparison.Ordinal))
                {
                    return i;
                }
            }
            return -1;
        }

        // Reescribe una fila por su prefijo: el texto que guarda el menu y el
        // que se ve. Hacen falta los dos, porque menuStrings solo se relee al
        // redibujar el menu entero.
        public static void Escribir(object menu, string prefijo, string texto)
        {
            try
            {
                if (menu == null)
                {
                    return;
                }
                int indice = IndiceDe(menu, prefijo);
                if (indice < 0)
                {
                    return;
                }
                CambiarTexto(menu, indice, texto);

                PropertyInfo p = Prop(menu.GetType(), "textObjects");
                object arr = p != null ? p.GetValue(menu) : null;
                if (arr == null)
                {
                    return;
                }
                PropertyInfo len = arr.GetType().GetProperty("Length");
                PropertyInfo idx = arr.GetType().GetProperty("Item");
                if ((int)len.GetValue(arr) <= indice)
                {
                    return;
                }
                var t = idx.GetValue(arr, new object[] { indice }) as Il2CppTMPro.TextMeshProUGUI;
                if (t != null)
                {
                    t.text = texto;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Filas] escribir: " + ex.Message);
            }
        }

        public static void CambiarTexto(object menu, int indice, string texto)
        {
            Il2CppStringArray filas = Opciones(menu);
            if (filas != null && indice >= 0 && indice < filas.Length)
            {
                filas[indice] = texto;
            }
        }

        // La etiqueta fisica de una fila, o null.
        public static Il2CppTMPro.TextMeshProUGUI Etiqueta(object menu, int indice)
        {
            PropertyInfo p = Prop(menu.GetType(), "textObjects");
            object arr = p != null ? p.GetValue(menu) : null;
            if (arr == null || indice < 0
                || (int)arr.GetType().GetProperty("Length").GetValue(arr) <= indice)
            {
                return null;
            }
            return arr.GetType().GetProperty("Item").GetValue(arr, new object[] { indice })
                as Il2CppTMPro.TextMeshProUGUI;
        }

        // Anade una fila al final. Devuelve true si la creo (false si ya estaba).
        public static bool Anadir(object menu, string texto, string prefijo)
        {
            try
            {
                PropertyInfo propOpciones = Prop(menu.GetType(), "menuStrings");
                if (propOpciones == null)
                {
                    return false;
                }
                Il2CppStringArray filas = propOpciones.GetValue(menu) as Il2CppStringArray;
                if (filas == null)
                {
                    return false;
                }
                for (int i = 0; i < filas.Length; i++)
                {
                    if (filas[i] != null && filas[i].StartsWith(prefijo, StringComparison.Ordinal))
                    {
                        return false;      // ya estaba
                    }
                }

                // PRIMERO LA FILA FISICA Y SOLO DESPUES EL TEXTO. Al reves
                // se rompe, y costo encontrarlo porque solo pasa si entras a
                // Settings nada mas cargar el juego: en ese momento el menu
                // todavia no tiene sus etiquetas montadas, Clonar se salia por
                // uno de sus return sin decir nada, y menuStrings crecia igual.
                // Resultado: 29 textos sobre 25 filas, tres opciones ensenando
                // el texto de otra y sin poder bajar hasta ellas.
                //
                // Si no se puede clonar, no se anade nada y se reintenta en la
                // siguiente apertura del menu, que es cuando ya esta montado.
                Etiquetas(menu, filas.Length);
                MedirCaja(menu, filas.Length);
                if (!Clonar(menu, filas.Length + 1, texto))
                {
                    MelonLogger.Warning("[Filas] '" + texto + "' no se anade todavia:"
                        + " el menu aun no tiene filas que clonar");
                    return false;
                }

                Il2CppStringArray nuevas = new Il2CppStringArray(filas.Length + 1);
                for (int i = 0; i < filas.Length; i++)
                {
                    nuevas[i] = filas[i];
                }
                nuevas[filas.Length] = texto;
                propOpciones.SetValue(menu, nuevas);

                AjustarAlto(menu, nuevas.Length);
                MelonLogger.Msg("[Filas] '" + texto + "' anadida ("
                    + filas.Length.ToString() + " -> " + nuevas.Length.ToString() + ")");
                return true;
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[Filas] " + ex);
                return false;
            }
        }

        // Anade una fila con barra y numero, como las de volumen o Framerate.
        // Devuelve la barra y su numero (null si ya estaba o no se pudo).
        //
        // La fila se crea como las de texto y despues se le pone una copia de
        // la barra de una fila del propio menu: la primera de "sliders" que
        // lleve numero. Se coloca a la misma distancia de nuestra etiqueta que
        // la original de la suya, y asi vale los dos montajes que tienen los
        // menus de ajustes:
        //
        //   - Con cajas (Video recien cargado): etiqueta y barra cuelgan de la
        //     caja de su fila, la distancia vertical es cero y la copia va a
        //     nuestra caja en la misma posicion.
        //   - Desenrollado: UnrollChildMenuitems.Start() saca, una sola vez, el
        //     contenido de cada caja y lo cuelga todo del contenedor
        //     conservando su posicion (Audio ya esta asi cuando lo tocamos).
        //     La copia va al contenedor, una fila mas abajo que la original
        //     por cada fila que nos separa.
        //
        // La barra y el numero hay que guardarlos AHORA: despues del
        // desenrollado no se sabe que hijo del contenedor era de que fila.
        public static bool AnadirDeslizador(object menu, string texto,
            out UnityEngine.UI.Slider barra, out Il2CppTMPro.TextMeshProUGUI numero)
        {
            barra = null;
            numero = null;
            try
            {
                if (IndiceDe(menu, texto) >= 0)
                {
                    return false;      // ya estaba
                }
                Il2Cpp.BaseSettingMenu m = menu as Il2Cpp.BaseSettingMenu;
                if (m == null || m.sliders == null || m.slidersText == null)
                {
                    return false;
                }
                UnityEngine.UI.Slider modelo = null;
                Il2CppTMPro.TextMeshProUGUI modeloNumero = null;
                for (int k = 0; k < m.sliders.Length && k < m.slidersText.Length; k++)
                {
                    if (m.sliders[k] != null && m.slidersText[k] != null)
                    {
                        modelo = m.sliders[k];
                        modeloNumero = m.slidersText[k];
                        break;
                    }
                }
                Il2CppTMPro.TextMeshProUGUI modeloEtiqueta =
                    modelo != null ? EtiquetaDe(menu, modelo.transform) : null;
                if (modeloEtiqueta == null)
                {
                    MelonLogger.Warning("[Filas] '" + texto + "': el menu no tiene una barra que copiar");
                    return false;
                }

                if (!Anadir(menu, texto, texto))
                {
                    return false;
                }
                Il2CppTMPro.TextMeshProUGUI etiqueta = Etiqueta(menu, IndiceDe(menu, texto));
                if (etiqueta == null)
                {
                    return false;
                }
                float dy = etiqueta.transform.localPosition.y - modeloEtiqueta.transform.localPosition.y;

                GameObject copia = Copiar(modelo.gameObject, etiqueta.transform.parent, dy);
                var barras = copia.GetComponentsInChildren<UnityEngine.UI.Slider>(true);
                barra = barras.Length > 0 ? barras[0] : null;
                var textos = copia.GetComponentsInChildren<Il2CppTMPro.TextMeshProUGUI>(true);
                if (textos.Length > 0)
                {
                    numero = textos[0];      // el numero va dentro de la barra
                }
                else if (modeloNumero.transform.parent == modelo.transform.parent)
                {
                    numero = Copiar(modeloNumero.gameObject, etiqueta.transform.parent, dy)
                        .GetComponent<Il2CppTMPro.TextMeshProUGUI>();
                }
                MelonLogger.Msg("[Filas] '" + texto + "' con barra (copia de la de '"
                    + modeloEtiqueta.text + "')");
                return true;
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[Filas] deslizador: " + ex);
                return false;
            }
        }

        private static GameObject Copiar(GameObject original, Transform padre, float dy)
        {
            GameObject copia = UnityEngine.Object.Instantiate(original);
            copia.name = "mod_" + original.name;
            copia.transform.SetParent(padre, false);
            copia.transform.localScale = original.transform.localScale;
            copia.transform.localRotation = original.transform.localRotation;
            copia.transform.localPosition = original.transform.localPosition + new Vector3(0f, dy, 0f);
            return copia;
        }

        // La etiqueta de la fila de un widget: la que cuelga de su mismo padre
        // a la altura mas parecida (en una caja solo hay una).
        private static Il2CppTMPro.TextMeshProUGUI EtiquetaDe(object menu, Transform widget)
        {
            Il2CppTMPro.TextMeshProUGUI mejor = null;
            float distancia = float.MaxValue;
            Il2CppStringArray filas = Opciones(menu);
            for (int i = 0; filas != null && i < filas.Length; i++)
            {
                Il2CppTMPro.TextMeshProUGUI t = Etiqueta(menu, i);
                if (t == null || t.transform.parent != widget.parent)
                {
                    continue;
                }
                float d = Math.Abs(t.transform.localPosition.y - widget.localPosition.y);
                if (d < distancia)
                {
                    distancia = d;
                    mejor = t;
                }
            }
            return mejor;
        }

        // Cuantas etiquetas fisicas hay frente a cuantos textos. Se deja una vez
        // por menu: es el numero que explicaba por que unas veces se clonaba y
        // otras no.
        private static readonly List<string> contadas = new List<string>();

        private static void Etiquetas(object menu, int textos)
        {
            try
            {
                string clave = menu.GetType().Name;
                if (contadas.Contains(clave))
                {
                    return;
                }
                contadas.Add(clave);
                PropertyInfo p = Prop(menu.GetType(), "textObjects");
                object arr = p != null ? p.GetValue(menu) : null;
                int n = arr != null
                    ? (int)arr.GetType().GetProperty("Length").GetValue(arr) : -1;
                MelonLogger.Msg("[Filas] " + clave + ": " + textos.ToString()
                    + " textos, " + n.ToString() + " etiquetas fisicas");
                if (arr != null && n > 0)
                {
                    PropertyInfo idx = arr.GetType().GetProperty("Item");
                    Jerarquia(idx.GetValue(arr, new object[] { 0 })
                        as Il2CppTMPro.TextMeshProUGUI, "primera");
                    Jerarquia(idx.GetValue(arr, new object[] { n - 1 })
                        as Il2CppTMPro.TextMeshProUGUI, "ultima");
                }
            }
            catch (Exception)
            {
            }
        }

        // De donde cuelga una etiqueta, con tamanos y componentes. Es la misma
        // sonda que resolvio el panel de Song Options: mirar la jerarquia de
        // verdad en vez de deducirla.
        private static void Jerarquia(Il2CppTMPro.TextMeshProUGUI t, string cual)
        {
            try
            {
                if (t == null)
                {
                    MelonLogger.Msg("[Filas]   " + cual + ": no hay etiqueta");
                    return;
                }
                Transform tr = t.transform;
                for (int nivel = 0; nivel < 4 && tr != null; nivel++)
                {
                    RectTransform r = tr.TryCast<RectTransform>();
                    string tam = r != null
                        ? r.rect.width.ToString("0") + "x" + r.rect.height.ToString("0")
                        : "-";
                    string comps = "";
                    var cs = tr.gameObject.GetComponents<Component>();
                    for (int i = 0; i < cs.Length; i++)
                    {
                        if (cs[i] != null)
                        {
                            comps += cs[i].GetIl2CppType().Name + " ";
                        }
                    }
                    MelonLogger.Msg("[Filas]   " + cual + " " + nivel.ToString() + " "
                        + tr.name + " [" + tam + "] hermano="
                        + tr.GetSiblingIndex().ToString() + " " + comps);
                    tr = tr.parent;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Filas] jerarquia: " + ex.Message);
            }
        }

        // Crea la fila fisica que falta, si falta. Devuelve si al terminar hay
        // al menos filasNecesarias: quien llama NO debe tocar menuStrings si
        // sale false.
        private static bool Clonar(object menu, int filasNecesarias, string texto)
        {
            PropertyInfo propTextos = Prop(menu.GetType(), "textObjects");
            PropertyInfo propFondos = Prop(menu.GetType(), "backgroundObjects");
            if (propTextos == null)
            {
                return false;
            }
            object arr = propTextos.GetValue(menu);
            if (arr == null)
            {
                return false;
            }
            PropertyInfo len = arr.GetType().GetProperty("Length");
            PropertyInfo idx = arr.GetType().GetProperty("Item");
            if (len == null || idx == null)
            {
                return false;
            }
            int n = (int)len.GetValue(arr);
            if (n >= filasNecesarias)
            {
                return true;      // ya hay filas fisicas de sobra
            }
            if (n < 1)
            {
                return false;     // el menu no tiene ni una fila que copiar
            }

            var ultimo = idx.GetValue(arr, new object[] { n - 1 }) as Il2CppTMPro.TextMeshProUGUI;
            if (ultimo == null)
            {
                return false;     // las etiquetas aun no estan montadas
            }

            // Una fila del menu NO es la etiqueta: es un contenedor de 1260x80
            // (recuadro de fondo + etiqueta + widget de valor) que cuelga de un
            // VerticalLayoutGroup, con un ScrollRect por encima y una mascara
            // suave que difumina lo que se acerca al borde.
            //
            // Clonar solo la etiqueta y colocarla a mano la dejaba DENTRO del
            // contenedor de la ultima fila, desbordando por debajo: el layout no
            // la contaba, el scroll no llegaba hasta ella y se quedaba fija en
            // la franja difuminada del fondo.
            Transform contenedor = ultimo.transform.parent;
            Transform layout = contenedor != null ? contenedor.parent : null;
            if (layout != null
                && layout.gameObject.GetComponent<UnityEngine.UI.VerticalLayoutGroup>() != null)
            {
                ClonarContenedor(menu, propTextos, propFondos, arr, n,
                                 ultimo, contenedor, layout, texto);
                return Suficientes(propTextos, menu, filasNecesarias);
            }
            ClonarSuelta(menu, propTextos, propFondos, arr, n, ultimo);
            return Suficientes(propTextos, menu, filasNecesarias);
        }

        // Se vuelve a leer el array en vez de fiarse: los clonadores tienen sus
        // propios caminos de error y lo unico que importa es el resultado.
        private static bool Suficientes(PropertyInfo propTextos, object menu, int hacen)
        {
            try
            {
                object arr = propTextos.GetValue(menu);
                if (arr == null)
                {
                    return false;
                }
                return (int)arr.GetType().GetProperty("Length").GetValue(arr) >= hacen;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Anade un contenedor de fila al final del layout, como hermano de los
        // del juego: asi lo coloca el propio VerticalLayoutGroup y entra en el
        // recorrido del scroll.
        private static void ClonarContenedor(object menu, PropertyInfo propTextos,
            PropertyInfo propFondos, object arr, int n, Il2CppTMPro.TextMeshProUGUI ultimo,
            Transform contenedor, Transform layout, string texto)
        {
            try
            {
                int indiceEtiqueta = ultimo.transform.GetSiblingIndex();

                GameObject clon = UnityEngine.Object.Instantiate(contenedor.gameObject);
                clon.name = "mod_row";
                clon.transform.SetParent(layout, false);
                clon.transform.SetSiblingIndex(contenedor.GetSiblingIndex() + 1);

                // Del clon se conservan el recuadro de fondo y la etiqueta. El
                // widget de valor (interruptor, desplegable, deslizador) sobra:
                // las filas Yes/No llevan el valor en el propio texto, y las de
                // barra se la ponen despues (AnadirDeslizador).
                Il2CppTMPro.TextMeshProUGUI etiqueta = null;
                UnityEngine.UI.Image fondo = null;
                Transform tr = clon.transform;
                for (int i = tr.childCount - 1; i >= 0; i--)
                {
                    Transform h = tr.GetChild(i);
                    if (i == indiceEtiqueta)
                    {
                        etiqueta = h.GetComponent<Il2CppTMPro.TextMeshProUGUI>();
                        continue;
                    }
                    if (fondo == null && i == 0
                        && h.GetComponent<Il2CppTMPro.TextMeshProUGUI>() == null)
                    {
                        fondo = h.GetComponent<UnityEngine.UI.Image>();
                        if (fondo != null)
                        {
                            continue;
                        }
                    }
                    UnityEngine.Object.Destroy(h.gameObject);
                }
                if (etiqueta == null)
                {
                    MelonLogger.Warning("[Filas] el clon no trae etiqueta; se descarta");
                    UnityEngine.Object.Destroy(clon);
                    ClonarSuelta(menu, propTextos, propFondos, arr, n, ultimo);
                    return;
                }
                etiqueta.text = texto;

                // El contenido del scroll no lo dimensiona el layout (no lleva
                // ContentSizeFitter), asi que hay que estirarlo a mano. El juego
                // deja una fila de holgura al final justamente para que la
                // ultima no caiga en el degradado de la mascara; sin estirar,
                // nuestra fila se come esa holgura.
                Estirar(layout, contenedor);

                Ampliar(propTextos, menu, arr, n, etiqueta);
                if (propFondos != null && fondo != null)
                {
                    object arrF = propFondos.GetValue(menu);
                    if (arrF != null)
                    {
                        PropertyInfo lenF = arrF.GetType().GetProperty("Length");
                        Ampliar(propFondos, menu, arrF, (int)lenF.GetValue(arrF), fondo);
                    }
                }

                UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(layout.TryCast<RectTransform>());
                MelonLogger.Msg("[Filas] contenedor anadido al layout de " + layout.name
                    + " (" + (n + 1).ToString() + " filas fisicas)");
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[Filas] clonar contenedor: " + ex);
            }
        }

        // El alto del contenedor de scroll, con LA FORMULA DEL JUEGO.
        //
        // Durante mucho tiempo se creyo que los menus de ajustes tenian un tope
        // duro de filas: General admitia dos nuestras y a la tercera el scroll
        // se quedaba corto y a la cuarta el menu se deformaba. Se intento
        // estirar el contenedor tres veces y siempre salio mal, asi que se dio
        // por imposible.
        //
        // El volcado ISIL del juego (Tools\isil-v1.1.0.6142) lo desmonto.
        // BaseSettingMenu.Awake() hace esto:
        //
        //     060 Move rax, [rdx+24]                  <- cuantas opciones hay
        //     062 Add rax, rax, 2                     <- + 2 de holgura
        //     066 Multiply xmm2, xmm2, [0x183065AD8]  <- x alto de fila
        //     067 Call RectTransform.SetSizeWithCurrentAnchors
        //
        // O sea (opciones + 2) * altoFila. Y cuadra al milimetro: General trae
        // 25 opciones y su contenedor mide 2160 = (25 + 2) * 80.
        //
        // Lo que fallaba no era estirar, era estirar MAL: se aplicaba una
        // formula inventada (relleno + filas*alto + separaciones) a un
        // RectTransform deducido subiendo desde la primera etiqueta, que no
        // siempre es el bueno. Aqui se repite la cuenta del juego sobre el
        // contenedor que el propio juego midio.
        //
        // COMO SE LOCALIZA. Por su valor, no por la jerarquia: la primera vez
        // que se toca un menu se anota cuantas opciones traia y cuanto medida
        // su contenedor, y de ahi sale el alto de fila. Si ese alto no sale
        // creible no se toca nada y se avisa.
        // ...Y SOLO SE TOCA CUANDO HACE FALTA. El "+2" de la formula es
        // holgura: el juego mide la caja para DOS filas mas de las que tiene,
        // asi que las dos primeras nuestras entran sin estirar nada. Por eso
        // esto funciono durante meses sin ajustar ningun alto.
        //
        // Estirar de mas rompio el menu de Audio, que esta montado distinto:
        //
        //     Video/General/Gameplay        Audio
        //       0 dropdown_label              0 dropdown_label  hermano=39
        //       1 graphicsapi   <- fila       1 main_container  <- directo
        //       2 main_container
        //
        // En los demas cada opcion tiene su caja y el layout coloca cajas; en
        // Audio las etiquetas cuelgan del contenedor mezcladas con los demas
        // widgets, asi que agrandarlo redistribuye todo y lo deforma. Como solo
        // le anadimos una fila, nunca hacia falta tocarlo.
        private class Medida
        {
            public RectTransform caja;
            public float altoFila;
            public int capacidad;      // filas que caben sin estirar
            public int originales;     // opciones del juego, sin las nuestras
            public bool avisado;       // el aviso de fallo, una vez y no mas
        }

        private static readonly Dictionary<string, Medida> medidas =
            new Dictionary<string, Medida>();

        private static Medida MedirCaja(object menu, int opciones)
        {
            string clave;
            try { clave = menu.GetType().Name; }
            catch (Exception) { clave = "?"; }

            // UNA MEDICION FALLIDA NO SE DA POR DEFINITIVA. Antes se anotaba
            // igual "para no reintentar en bucle", y eso convertia un fallo
            // de un momento en un fallo para toda la sesion: si la primera vez
            // que se tocaba un menu su contenedor aun no tenia tamano —justo
            // lo que pasa al entrar a Settings recien abierto el juego—, la
            // caja quedaba como desconocida y AjustarAlto no volvia a estirar
            // ese menu. Las filas que no cabian en la holgura se salian y el
            // menu se movia.
            //
            // Reintentar no cuesta: esto solo corre al abrir un menu.
            //
            // PERO SE MIDE CONTRA LAS OPCIONES ORIGINALES, las que traia el
            // juego, que se anotan la primera vez y no cambian. Si se midiera
            // con las de ahora, en un reintento ya contarian filas nuestras
            // que el contenedor no tiene sitio para ellas, y el alto de fila
            // saldria falso —77 en vez de 80—, lo justo para que una fila se
            // saliera sin que nada avisara.
            Medida m;
            bool existia = medidas.TryGetValue(clave, out m);
            if (existia && m.caja != null)
            {
                return m;
            }
            if (!existia)
            {
                m = new Medida();
                m.originales = opciones;
                medidas[clave] = m;
            }
            opciones = m.originales;
            try
            {
                UnityEngine.Component c = menu as UnityEngine.Component;
                if (c == null)
                {
                    return m;
                }
                var grupos = c.GetComponentsInChildren<
                    UnityEngine.UI.VerticalLayoutGroup>(true);
                for (int i = 0; i < grupos.Length; i++)
                {
                    RectTransform r = grupos[i] != null
                        ? grupos[i].transform.TryCast<RectTransform>() : null;
                    if (r == null || r.rect.height <= 0f)
                    {
                        continue;
                    }
                    float alto = r.rect.height / (opciones + 2);
                    if (alto < 20f || alto > 200f)
                    {
                        continue;      // no cuadra con la formula: no es esta
                    }
                    m.caja = r;
                    m.altoFila = alto;
                    m.capacidad = opciones + 2;
                    MelonLogger.Msg("[Filas] " + clave + ": caja " + r.name + " mide "
                        + r.rect.height.ToString("0") + " para " + opciones.ToString()
                        + " opciones -> fila de " + alto.ToString("0"));
                    return m;
                }
                if (!m.avisado)
                {
                    m.avisado = true;
                    MelonLogger.Warning("[Filas] " + clave + ": no se localizo el contenedor"
                        + " de scroll todavia; se reintenta al volver a abrir el menu");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Filas] medir: " + ex.Message);
            }
            return m;
        }

        private static void AjustarAlto(object menu, int filas)
        {
            try
            {
                string clave = menu.GetType().Name;
                Medida m;
                if (!medidas.TryGetValue(clave, out m) || m.caja == null)
                {
                    return;
                }
                if (filas <= m.capacidad)
                {
                    return;      // entra en la holgura que el juego ya dejo
                }
                float hacen = (filas + 2) * m.altoFila;
                if (m.caja.rect.height >= hacen - 1f)
                {
                    return;
                }
                bool desenrollada = Desenrollada(m.caja);
                if (desenrollada)
                {
                    FijarArriba(m.caja);
                }
                float antes = m.caja.rect.height;
                m.caja.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, hacen);
                if (desenrollada)
                {
                    // Que crezca solo hacia abajo: el borde de arriba, quieto.
                    float pivote = m.caja.pivot.y;
                    Vector2 p = m.caja.anchoredPosition;
                    p.y -= (hacen - antes) * (1f - pivote);
                    m.caja.anchoredPosition = p;
                }
                UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(m.caja);
                MelonLogger.Msg("[Filas] " + clave + ": caja a "
                    + hacen.ToString("0") + " para " + filas.ToString() + " filas");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Filas] alto: " + ex.Message);
            }
        }

        // Audio esta "desenrollado" (UnrollChildMenuitems): etiquetas, cajas y
        // widgets cuelgan directamente del contenedor, anclados a el. Al
        // agrandarlo se movian y estiraban todos (el desplegable de Audio
        // Backend se volvia un recuadro enorme y las filas bajaban). Se
        // reconoce por tener etiquetas como hijas directas.
        private static bool Desenrollada(RectTransform caja)
        {
            for (int i = 0; i < caja.childCount; i++)
            {
                if (caja.GetChild(i).GetComponent<Il2CppTMPro.TextMeshProUGUI>() != null)
                {
                    return true;
                }
            }
            return false;
        }

        // Ancla cada hijo al borde de arriba del contenedor sin moverlo: misma
        // distancia al borde superior y mismo alto. Asi, al agrandar la caja,
        // nada se mueve ni cambia de tamano.
        private static void FijarArriba(RectTransform caja)
        {
            float arriba = caja.rect.yMax;
            for (int i = 0; i < caja.childCount; i++)
            {
                RectTransform h = caja.GetChild(i).TryCast<RectTransform>();
                if (h == null)
                {
                    continue;
                }
                if (h.anchorMin.y == 1f && h.anchorMax.y == 1f)
                {
                    continue;      // ya anclado arriba
                }
                Rect r = h.rect;
                float y = h.localPosition.y;
                float sup = y + r.yMax - arriba;     // <= 0: por debajo del borde
                float inf = y + r.yMin - arriba;
                Vector2 amin = h.anchorMin, amax = h.anchorMax;
                amin.y = 1f; amax.y = 1f;
                h.anchorMin = amin;
                h.anchorMax = amax;
                Vector2 omin = h.offsetMin, omax = h.offsetMax;
                omin.y = inf; omax.y = sup;
                h.offsetMin = omin;
                h.offsetMax = omax;
            }
        }

        // Crece el contenido del scroll la altura de una fila.
        private static void Estirar(Transform layout, Transform contenedor)
        {
            try
            {
                RectTransform rl = layout.TryCast<RectTransform>();
                RectTransform rc = contenedor.TryCast<RectTransform>();
                if (rl == null || rc == null || rc.rect.height <= 0f)
                {
                    return;
                }
                rl.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                                             rl.rect.height + rc.rect.height);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Filas] estirar: " + ex.Message);
            }
        }

        // Copia un array de Il2Cpp con un elemento mas al final.
        private static void Ampliar(PropertyInfo propiedad, object menu, object arr,
                                    int n, object nuevo)
        {
            PropertyInfo idx = arr.GetType().GetProperty("Item");
            object arrNuevo = Activator.CreateInstance(arr.GetType(), new object[] { n + 1 });
            PropertyInfo idxN = arrNuevo.GetType().GetProperty("Item");
            for (int i = 0; i < n; i++)
            {
                idxN.SetValue(arrNuevo, idx.GetValue(arr, new object[] { i }), new object[] { i });
            }
            idxN.SetValue(arrNuevo, nuevo, new object[] { n });
            propiedad.SetValue(menu, arrNuevo);
        }

        // Camino antiguo, por si algun menu no monta sus filas sobre un
        // VerticalLayoutGroup: clona la etiqueta suelta y la coloca a mano.
        private static void ClonarSuelta(object menu, PropertyInfo propTextos,
            PropertyInfo propFondos, object arr, int n, Il2CppTMPro.TextMeshProUGUI ultimo)
        {
            PropertyInfo propPaso = Prop(menu.GetType(), "textPositionDifference");
            PropertyInfo idx = arr.GetType().GetProperty("Item");

            Vector3 paso = Vector3.zero;
            if (propPaso != null)
            {
                Vector3 d = (Vector3)propPaso.GetValue(menu);
                paso = new Vector3(0f, -d.y, 0f);
            }
            if (paso.sqrMagnitude < 0.0001f && n >= 2)
            {
                var previo = idx.GetValue(arr, new object[] { n - 2 }) as Il2CppTMPro.TextMeshProUGUI;
                if (previo != null)
                {
                    paso = ultimo.transform.localPosition - previo.transform.localPosition;
                }
            }
            if (paso.sqrMagnitude < 0.0001f)
            {
                paso = new Vector3(0f, -80f, 0f);
            }

            var nuevo = UnityEngine.Object.Instantiate(ultimo);
            nuevo.name = "FilaMod";
            nuevo.transform.SetParent(ultimo.transform.parent, false);
            nuevo.transform.localScale = ultimo.transform.localScale;
            nuevo.transform.localRotation = ultimo.transform.localRotation;
            nuevo.transform.localPosition = ultimo.transform.localPosition + paso;
            nuevo.transform.SetSiblingIndex(ultimo.transform.GetSiblingIndex() + 1);
            // La fila clonada puede venir de una de tipo Yes/No y arrastrar su
            // palomita y su texto de valor; la nuestra es de accion.
            for (int i = nuevo.transform.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(nuevo.transform.GetChild(i).gameObject);
            }

            object arrNuevo = Activator.CreateInstance(arr.GetType(), new object[] { n + 1 });
            PropertyInfo idxN = arrNuevo.GetType().GetProperty("Item");
            for (int i = 0; i < n; i++)
            {
                idxN.SetValue(arrNuevo, idx.GetValue(arr, new object[] { i }), new object[] { i });
            }
            idxN.SetValue(arrNuevo, nuevo, new object[] { n });
            propTextos.SetValue(menu, arrNuevo);

            ClonarFondo(menu, propFondos, paso);
        }

        private static void ClonarFondo(object menu, PropertyInfo propFondos, Vector3 paso)
        {
            try
            {
                if (propFondos == null)
                {
                    return;
                }
                object arr = propFondos.GetValue(menu);
                if (arr == null)
                {
                    return;
                }
                PropertyInfo len = arr.GetType().GetProperty("Length");
                PropertyInfo idx = arr.GetType().GetProperty("Item");
                int n = (int)len.GetValue(arr);
                if (n < 1)
                {
                    return;
                }
                var ultimo = idx.GetValue(arr, new object[] { n - 1 }) as UnityEngine.UI.Image;
                object nuevo = null;
                if (ultimo != null)
                {
                    var clon = UnityEngine.Object.Instantiate(ultimo);
                    clon.name = "FilaModBg";
                    clon.transform.SetParent(ultimo.transform.parent, false);
                    clon.transform.localScale = ultimo.transform.localScale;
                    clon.transform.localRotation = ultimo.transform.localRotation;
                    clon.transform.localPosition = ultimo.transform.localPosition + paso;
                    clon.transform.SetSiblingIndex(ultimo.transform.GetSiblingIndex() + 1);
                    nuevo = clon;
                }
                object arrNuevo = Activator.CreateInstance(arr.GetType(), new object[] { n + 1 });
                PropertyInfo idxN = arrNuevo.GetType().GetProperty("Item");
                for (int i = 0; i < n; i++)
                {
                    idxN.SetValue(arrNuevo, idx.GetValue(arr, new object[] { i }), new object[] { i });
                }
                idxN.SetValue(arrNuevo, nuevo, new object[] { n });
                propFondos.SetValue(menu, arrNuevo);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Filas] fondo: " + ex.Message);
            }
        }
    }
}
