#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class HashiGameDisplaySetup
{
    private const string ScenePath = "Assets/Scenes/Game.unity";

    [MenuItem("Tools/Hashi/Instalar vista Game horizontal vertical")]
    public static void Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorUtility.DisplayDialog("Hashi", "Sal del modo Play antes de instalar.", "Aceptar"); return; }
        if (!EditorUtility.DisplayDialog("Hashi", "Se añadirá a Game un componente de presentación para vertical y horizontal. No se sustituirá el prefab ni los sprites. Haz una copia del proyecto antes de continuar.", "Continuar", "Cancelar")) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string previous = SceneManager.GetActiveScene().path;
        try
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Canvas canvas = null; GameMain game = null;
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name == "Canvas") canvas = root.GetComponent<Canvas>();
                var candidate = root.GetComponentInChildren<GameMain>(true);
                if (candidate != null) game = candidate;
            }
            if (canvas == null || game == null) throw new Exception("Faltan Canvas o GameMain en la escena Game.");
            var existing = canvas.GetComponent<HashiGameDisplay>();
            if (existing != null)
            {
                Validate(existing);
                Debug.Log("Hashi: la vista Game ya está instalada; se conserva su configuración.");
            }
            else
            {
                var so = new SerializedObject(game);
                var board = ReadReference<RectTransform>(so, "gamePanelRect");
                var title = ReadReference<Text>(so, "statusText");
                var buttonsObject = ReadReference<GameObject>(so, "levelButtons");
                var area = board != null ? board.parent as RectTransform : null;
                var top = title != null ? title.transform.parent as RectTransform : null;
                var row = top != null ? top.Find("RightButtons") as RectTransform : null;
                var victory = canvas.GetComponent<HashiVictoryUI>();
                if (board == null || title == null || buttonsObject == null || area == null || top == null || row == null || victory == null || victory.streakText == null)
                    throw new Exception("Faltan referencias de GameMain, RightButtons o celebración. Comprueba que los instaladores anteriores estén aplicados.");
                if (area.parent != canvas.transform || top.parent != canvas.transform || victory.streakText.transform.parent != canvas.transform || row.GetComponent<HorizontalLayoutGroup>() == null)
                    throw new Exception("La jerarquía de Game no coincide con la esperada; no se han hecho cambios.");
                if ((buttonsObject.transform as RectTransform) == null || buttonsObject.transform.parent != area)
                    throw new Exception("Los botones de victoria no están dentro de GamePanelParent.");
                var view = canvas.gameObject.AddComponent<HashiGameDisplay>();
                view.board = board; view.boardArea = area; view.top = top; view.topButtons = row;
                view.title = title; view.streak = victory.streakText; view.victoryButtons = buttonsObject.transform as RectTransform;
                view.landscapeTopMargin = ReadFloat(so, "topMargin", 165f);
                view.bottomMarginWithVictory = ReadFloat(so, "bottomMargin", 150f);
                view.portraitBottomMargin = view.bottomMarginWithVictory;
                view.sideMargin = ReadFloat(so, "sideMargin", 30f);
                view.maximumBoardScale = ReadFloat(so, "maxBoardScale", 3f);
                Validate(view);
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene)) throw new Exception("No se pudo guardar la escena Game.");
                Debug.Log("Hashi: vista de Game instalada; botones y textos verticales, tablero horizontal ampliado. Prefab conservado.");
            }
            if (!string.IsNullOrEmpty(previous) && System.IO.File.Exists(previous) && previous != ScenePath)
                EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
            EditorUtility.DisplayDialog("Hashi", "Instalación terminada. Prueba Game en ambas orientaciones, el giro y la victoria también en Android.", "Aceptar");
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            EditorUtility.DisplayDialog("Hashi", "No se completó la instalación. Revisa la consola. Si hiciera falta, restaura tu copia.\n" + e.Message, "Aceptar");
        }
    }

    [MenuItem("Tools/Hashi/Comprobar vista Game")]
    public static void Check()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorUtility.DisplayDialog("Hashi", "Sal del modo Play antes de comprobar.", "Aceptar"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string previous = SceneManager.GetActiveScene().path;
        try
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            HashiGameDisplay view = null;
            foreach (var root in scene.GetRootGameObjects())
            {
                var candidate = root.GetComponentInChildren<HashiGameDisplay>(true);
                if (candidate != null) view = candidate;
            }
            if (view == null) throw new Exception("Primero ejecuta Instalar vista Game horizontal vertical.");
            Validate(view);
            float oldScale = HashiGameDisplay.FitScale(1860f, 765f, 1300f, 650f, 3f);
            float newScale = HashiGameDisplay.FitScale(1860f, 830f, 1300f, 650f, 3f);
            if (newScale <= oldScale || newScale * 650f > 830.01f || newScale * 1300f > 1860.01f)
                throw new Exception("Falló la comprobación matemática del tablero horizontal.");
            if (!Mathf.Approximately(HashiGameDisplay.FitScale(5000, 5000, 100, 100, 3), 3))
                throw new Exception("Falló el límite de escala del tablero.");
            Debug.Log("Hashi: referencias de vista y cálculo del tablero verificados. Comprueba los controles, giro y victoria en Play y Android.");
            if (!string.IsNullOrEmpty(previous) && System.IO.File.Exists(previous) && previous != ScenePath)
                EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
        }
        catch (Exception e) { Debug.LogException(e); }
    }

    private static T ReadReference<T>(SerializedObject so, string name) where T : UnityEngine.Object
    {
        var p = so.FindProperty(name);
        return p != null ? p.objectReferenceValue as T : null;
    }
    private static float ReadFloat(SerializedObject so, string name, float fallback)
    {
        var p = so.FindProperty(name);
        return p != null ? p.floatValue : fallback;
    }
    private static void Validate(HashiGameDisplay v)
    {
        if (v.board == null || v.boardArea == null || v.top == null || v.topButtons == null || v.title == null || v.streak == null || v.victoryButtons == null || v.topButtons.GetComponent<HorizontalLayoutGroup>() == null)
            throw new Exception("Faltan referencias en HashiGameDisplay; compruébalas en el Inspector.");
    }
}
#endif
