/* Offline behavior checks for the design mockup. Run with node Tests/AbilityTray.cjs. */
const assert=require("node:assert/strict");
const vm=require("node:vm");
const path=require("node:path");
const html=require("node:fs").readFileSync(path.join(__dirname,"../Design/AbilityTray.html"),"utf8");
const script=html.split("<script>")[1].split("</script>")[0];
const nodes={},listeners={},store={};
const context=vm.createContext({
 document:{getElementById:id=>nodes[id]??={},addEventListener:(k,fn)=>listeners[k]=fn},
 localStorage:{getItem:k=>store[k],setItem:(k,v)=>store[k]=v},
 setInterval(){},window:{addEventListener(){}}
});
const run=code=>vm.runInContext(code,context);
run(script);
function click(id,dataset={},type="click"){
 listeners[type]({target:{closest:()=>({id,dataset})},preventDefault(){}});
}
function check(code){assert.ok(run(code),code)}
click("",{use:"10"},"contextmenu");
check("left.s1===4");
click("",{mode:"2"});
click("",{event:"light"});
check("left.s1===4");
click("",{event:"heavy"});
check("left.s1===3 && shield===4");
click("",{event:"light"});
check("shield===0 && left.s1===3");
run("tick(12);armor=8;impact(20,false)");
check("left.s1===3");
run("left.s1=1;impact(24,false)");
check("left.s1===1");
click("",{use:"10"});
check("left.s1===0 && shield===24");
run("reset();settings.mode[11]=2;impact(20,true)");
check("left.dice===3 && left.s1===4 && reaction===6");
run("tick(6);use(11);tick(3)");
check("left.dice===3 && !remaining(11)");
run("reset();settings.mode[4]=1;eventOf('kill')");
check("left.dice===4");
run("settings.mode[4]=2;eventOf('kill');eventOf('kill')");
check("left.dice===3");
run("reset();settings.mode[7]=2;eventOf('threat')");
check("casting.auto && casting.i===7");
click("master");
run("tick(6);impact(30,false);eventOf('kill')");
check("!casting && left.s1===4 && left.dice===4 && settings.mode[10]===2");
run("use(7);tick(.75)");
check("casting && left.s1===4");
run("tick(.25)");
check("armor===30 && left.s1===3");
click("master");
run("eventOf('kill')");
check("left.dice===3 && settings.mode[4]===2");
run("reset();left.s1=1;settings.reserve[10]=false;use(7);impact(20,false);tick(1)");
check("armor===30 && left.s1===0 && shield===0");
run("reset();use(9);tick(1);use(3)");
check("remaining(3)===30 && !remaining(9) && !use(6)");
click("",{tray:"1"});
check("tray===1");
click("",{tray:"1"});
check("tray===-1");
console.log("PASS · three trays, Shield thresholds and reserve, Parry, auto lunge, timers, Auto pause, casting and slot contention");
