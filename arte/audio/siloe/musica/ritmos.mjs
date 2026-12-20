// Clave de son 2-3. Dos golpes de conga abiertos al final de cada célula.
export function salsa(q,b,energia,fin=16){
    const {golpe:g}=q;
    function hit(k,t,v){if(t<fin)g(k,t,v*energia);}
    for(let n=0;n<16;n++){
        hit(82,n+.035,[48,39,70,43][n%4]);
        if(n%2===0)hit(42,n,[54,39,49,59][n/2%4]);
    }
    for(let t of [2,4,8,11,14])hit(75,t,75);
    for(let i of [0,8]){
        for(let [k,t,v] of [[62,0,47],[62,1,37],[60,2,87],[62,3,41],[62,4,56],[62,5,38],[63,6,88],[63,7,76]])
            hit(k,t+i+.03,v);
        hit(36,i,63);hit(36,i+5.98,74);
        if(b>=4 && b!==8 && b!==9){
            hit(56,i,66);hit(56,i+3,47);hit(56,i+4,68);hit(56,i+6,51);
        }
    }
    if(b%2)for(let [t,v] of [[4,85],[5,66],[12,85],[13,68]])hit(64,t,v);
}
export function corte(q,inicio=12){
    const {golpe:g}=q;
    for(let [k,t,v] of [[66,0,94],[66,.92,75],[65,1.44,69],[65,2,99],[65,2.5,71],[66,3,104],[49,4,70]])g(k,t+inicio,v);
}
