using System;
using System.Security.Cryptography;
using System.Text;

// Claves compactas: ignoran nombre, reflejos y giros de los tableros cuadrados.
public static class HashiPuzzleKey
{
    public static string FromMap(MapData map)
    {
        if(map==null || map.data==null) throw new ArgumentNullException("map");
        int w=map.Width(), h=map.Height();
        string best=null;
        for(int transpose=0;transpose<(w==h ? 2 : 1);transpose++)
        for(int flipX=0;flipX<2;flipX++) for(int flipY=0;flipY<2;flipY++) {
            var chars=new char[w*h];
            for(int x=0;x<w;x++) for(int y=0;y<h;y++) {
                int a=transpose==1 ? y : x, b=transpose==1 ? x : y;
                if(flipX==1) a=w-1-a;
                if(flipY==1) b=h-1-b;
                chars[a*h+b]=(char)('0'+map.data[x,y]);
            }
            string form=new string(chars);
            if(best==null || String.CompareOrdinal(form,best)<0) best=form;
        }
        string text=w+"x"+h+":"+best;
        using(var sha=SHA256.Create()){
            byte[] hash=sha.ComputeHash(Encoding.UTF8.GetBytes(text));
            var result=new StringBuilder(64);
            foreach(byte b in hash) result.Append(b.ToString("x2"));
            return result.ToString();
        }
    }
}
