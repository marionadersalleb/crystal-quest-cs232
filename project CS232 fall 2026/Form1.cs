using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
namespace project_CS232_fall_2026
{
    public class tile
    {
        public int x, y, w, kind;
        public int dx, dy, minx, maxx, miny, maxy;
        public Bitmap a, b, c;
        public void drawmytile(Graphics g, int camx) 
        {
            int sx = x - camx;
            int n = w / 45;
            if (sx > 960 || sx + w < 0)
            {
                n = 0;
            }
            for (int i = 0; i < n; i++)
            {
                if (kind == 0)
                {
                    g.DrawImage(a, sx + i * 45, y);
                    for (int yy = y + 45; yy < 540; yy += 45)
                    {
                        g.DrawImage(b, sx + i * 45, yy);
                    }
                }
                else
                {
                    Bitmap img = b;
                    if (i == n - 1)
                    {
                        img = c;
                    }
                    if (i == 0)
                    {
                        img = a;
                    }
                    g.DrawImage(img, sx + i * 45, y);
                }
            }
        }
    }
    public class cladder
    {
        public int x, y, h;
        public Bitmap top, mid;
        public void drawmyimage(Graphics g, int camx)
        {
            g.DrawImage(top, x - camx, y);
            for (int yy = y + 45; yy < y + h; yy += 45)
            {
                g.DrawImage(mid, x - camx, yy);
            }
        }
    }
    public class cbox
    {
        public int x, y, w, h, hp;
        public int ox, oy, n;
        public Bitmap img;
        public void drawmyimage(Graphics g, int camx)
        {
            for (int k = 0; k < n; k++)
            {
                g.DrawImage(img, x - camx + ox, y + oy + k * 45);
            }
        }
    }
    public class cimage
    {
        public int x, y, kind, vx, vy;
        public Bitmap img;
        public void drawmyimage(Graphics g, int camx)
        {
            g.DrawImage(img, x - camx, y);
        }
    }
    public class cimageframe
    {
        public int x, y, w, h, ox, oy;
        public int kind, hp, maxhp, counter, lasertime, laserdir;
        public int dir, diry, minx, maxx, miny, maxy;
        public List<Bitmap> limgs = new List<Bitmap>();
        public int ind_img = 0;
        public void drawmyimage(Graphics g, int camx)
        {
            g.DrawImage(limgs[ind_img], x - camx + ox, y + oy);
        }
    }
    public partial class Form1 : Form
    {
        Bitmap off_image;
        Rectangle source = new Rectangle();
        Rectangle dest = new Rectangle();
        Timer t = new Timer();
        Random rand = new Random();

        cimageframe hero = new cimageframe();
        List<tile> tiles = new List<tile>();
        List<cladder> ladders = new List<cladder>();
        List<cimage> items = new List<cimage>();
        List<cimageframe> enemies = new List<cimageframe>();
        List<cimage> bullets = new List<cimage>();
        List<cimage> ebullets = new List<cimage>();
        List<cbox> springs = new List<cbox>();
        List<cbox> spikes = new List<cbox>();
        List<cbox> walls = new List<cbox>();
        cbox gate = new cbox();

        Bitmap bgimg, tgrass, tdirt, thl, thm, thr, tel, tem, ter, ladtop, ladmid;
        Bitmap coinimg, heartimg, shardimg, shieldimg, fireimg, sawimg;
        Bitmap springimg, spikesimg, wallimg, gateimg, flag1, flag2, flagicon;
        Bitmap s1, s2, f1, f2, l1, l2, fr1, fr2, b1, b2;

        int vy, jumps, lastx, lasty;
        bool grounded, climbing;
        bool kleft, kright, kup, kdown, kc, kspace, mleft;

        int lives, score, best, energy, cool, invul, shards;
        bool shield, laser, rage, saved;

        int level, state, worldw, flagx, camx;
        int bosscounter, lasercounter;
        int flagcounter, flagframe, enemycounter, enemyframe;
        int walkcounter, walkframe, climbcounter, climbframe, blinkcounter;
        bool blink;
        int msgnum, msgtime;

        Font fhud = new Font("Arial", 14);
        Font fmsg = new Font("Arial", 24);
        Font ftitle = new Font("Arial", 44);
        Font ftext = new Font("Arial", 18);

        public Form1()
        {
            InitializeComponent();
            this.Paint += Form1_Paint;
            this.Load += Form1_Load;
            this.WindowState = FormWindowState.Maximized;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            this.MouseDown += Form1_MouseDown;
            this.MouseUp += Form1_MouseUp;
            t.Interval = 20;
            t.Start();
            t.Tick += T_Tick;
        }

        private void T_Tick(object sender, EventArgs e)
        {
            updateanimation();
            if (state == 0)
            {
                updategame();
            }
            if (state == 0 && msgtime > 0)
            {
                msgtime--;
            }
            if ((state == 1 || state == 2) && saved == false)
            {
                saved = true;
                savebest();
            }
            DrawDBuffer(this.CreateGraphics());
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            int s = state;
            if (s == 3)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    startgame();
                }
            }
            if (s == 0 || s == 4)
            {
                if (e.KeyCode == Keys.P)
                {
                    pausegame();
                }
            }
            if (s == 1 || s == 2)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    restart();
                }
            }
            if (s == 0)
            {
                gamekeys(e);
            }
            DrawDBuffer(this.CreateGraphics());
        }

        void gamekeys(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                kleft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                kright = true;
            }
            if (e.KeyCode == Keys.Up)
            {
                jumporclimb();
                kup = true;
            }
            if (e.KeyCode == Keys.Down)
            {
                if (onladder(-5))
                {
                    climbing = true;
                }
                kdown = true;
            }
            if (e.KeyCode == Keys.Space)
            {
                shoot();
                kspace = true;
            }
            if (e.KeyCode == Keys.X)
            {
                shoottriple();
            }
            if (e.KeyCode == Keys.C)
            {
                kc = true;
            }
        }

        void pausegame()
        {
            if (state == 0)
            {
                state = 4;
            }
            else
            {
                state = 0;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                kleft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                kright = false;
            }
            if (e.KeyCode == Keys.Up)
            {
                kup = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                kdown = false;
            }
            if (e.KeyCode == Keys.C)
            {
                kc = false;
            }
            if (e.KeyCode == Keys.Space)
            {
                kspace = false;
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            int s = state;
            if (s == 3)
            {
                startgame();
            }
            if (s == 0)
            {
                int xmouse = e.X * 960 / this.ClientSize.Width + camx;
                if (xmouse < hero.x)
                {
                    hero.dir = -1;
                }
                else
                {
                    hero.dir = 1;
                }
                if (e.Button == MouseButtons.Left)
                {
                    shoot();
                    mleft = true;
                }
                if (e.Button == MouseButtons.Right)
                {
                    shoottriple();
                }
            }
            DrawDBuffer(this.CreateGraphics());
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mleft = false;
            }
        }

        void updateanimation()
        {
            flagcounter++;
            if (flagcounter >= 10)
            {
                flagcounter = 0;
                if (flagframe == 0)
                {
                    flagframe = 1;
                }
                else
                {
                    flagframe = 0;
                }
            }
            enemycounter++;
            if (enemycounter >= 8)
            {
                enemycounter = 0;
                if (enemyframe == 0)
                {
                    enemyframe = 1;
                }
                else
                {
                    enemyframe = 0;
                }
            }
            walkcounter++;
            if (walkcounter >= 6)
            {
                walkcounter = 0;
                if (walkframe == 0)
                {
                    walkframe = 1;
                }
                else
                {
                    walkframe = 0;
                }
            }
            blinkcounter++;
            if (blinkcounter >= 4)
            {
                blinkcounter = 0;
                if (blink == true)
                {
                    blink = false;
                }
                else
                {
                    blink = true;
                }
            }
        }

        void updategame()
        {
            if (cool > 0)
            {
                cool--;
            }
            if (invul > 0)
            {
                invul--;
            }
            autofire();
            movetiles();
            movehero();
            checkfall();
            checkspikes();
            moveenemies();
            movebullets();
            moveenemybullets();
            uselaser();
            removedeadenemies();
            collectitems();
            checkboss();
            if (checkflag() == false)
            {
                movecamera();
            }
        }

        void autofire()
        {
            if (kspace == true || mleft == true)
            {
                shoot();
            }
        }

        void movetiles()
        {
            for (int i = 0; i < tiles.Count; i++)
            {
                tile ptrav = tiles[i];
                if (ptrav.dy != 0)
                {
                    ptrav.y += ptrav.dy;
                    if (ptrav.y <= ptrav.miny || ptrav.y >= ptrav.maxy)
                    {
                        ptrav.dy = -ptrav.dy;
                    }
                }
                if (ptrav.dx != 0)
                {
                    ptrav.x += ptrav.dx;
                    if (ptrav.x <= ptrav.minx || ptrav.x + ptrav.w >= ptrav.maxx)
                    {
                        ptrav.dx = -ptrav.dx;
                    }
                }
            }
        }

        void movehero()
        {
            if (kleft == true)
            {
                hero.x -= 6;
                hero.dir = -1;
            }
            if (kright == true)
            {
                hero.x += 6;
                hero.dir = 1;
            }
            if (hero.x < 0)
            {
                hero.x = 0;
            }
            if (hero.x + hero.w > worldw)
            {
                hero.x = worldw - hero.w;
            }
            blockbywalls();
            blockbygate();
            if (climbing == true && onladder(-5) == false)
            {
                climbing = false;
            }
            if (climbing == true)
            {
                climb();
            }
            else
            {
                fall();
            }
        }

        void blockbywalls()
        {
            for (int i = 0; i < walls.Count; i++)
            {
                cbox ptrav = walls[i];
                if (hero.x + hero.w > ptrav.x && hero.x < ptrav.x + ptrav.w)
                {
                    if (hero.x + hero.w / 2 < ptrav.x + ptrav.w / 2)
                    {
                        hero.x = ptrav.x - hero.w;
                    }
                    else
                    {
                        hero.x = ptrav.x + ptrav.w;
                    }
                    if (msgtime == 0)
                    {
                        showmsg(4);
                    }
                }
            }
        }

        void blockbygate()
        {
            if (shards < 3 && hero.x + hero.w > gate.x && hero.x < gate.x + 45)
            {
                hero.x = gate.x - hero.w;
                if (msgtime == 0)
                {
                    showmsg(5);
                }
            }
        }

        void jumporclimb()
        {
            if (onladder(10))
            {
                climbing = true;
            }
            else
            {
                if (kup == false)
                {
                    jump();
                }
            }
        }

        void jump()
        {
            if (grounded == true)
            {
                vy = -15;
                jumps = 1;
                grounded = false;
            }
            else
            {
                if (jumps < 2)
                {
                    vy = -14;
                    jumps = 2;
                }
            }
        }

        void climb()
        {
            vy = 0;
            if (kup == true)
            {
                hero.y -= 4;
            }
            if (kdown == true)
            {
                hero.y += 4;
            }
            if (kup == true || kdown == true)
            {
                climbcounter++;
                if (climbcounter >= 3)
                {
                    climbcounter = 0;
                    if (climbframe == 0)
                    {
                        climbframe = 1;
                    }
                    else
                    {
                        climbframe = 0;
                    }
                }
            }
            grounded = false;
        }

        void fall()
        {
            int oldbottom = hero.y + hero.h;
            vy += 1;
            if (vy > 18)
            {
                vy = 18;
            }
            hero.y += vy;
            grounded = false;
            for (int i = 0; i < tiles.Count; i++)
            {
                tile ptrav = tiles[i];
                if (vy >= 0 && hero.x + hero.w > ptrav.x && hero.x < ptrav.x + ptrav.w && oldbottom <= ptrav.y + 10 && hero.y + hero.h >= ptrav.y)
                {
                    hero.y = ptrav.y - hero.h;
                    vy = 0;
                    grounded = true;
                    jumps = 0;
                    if (ptrav.kind != 2)
                    {
                        lastx = hero.x;
                        lasty = hero.y;
                    }
                    hero.x += ptrav.dx;
                }
            }
            for (int i = 0; i < springs.Count; i++)
            {
                cbox ptrav = springs[i];
                if (vy > 0 && hero.x + hero.w > ptrav.x && hero.x < ptrav.x + ptrav.w && oldbottom <= ptrav.y + 10 && hero.y + hero.h >= ptrav.y)
                {
                    hero.y = ptrav.y - hero.h;
                    vy = -26;
                    jumps = 1;
                }
            }
        }

        bool onladder(int margin)
        {
            int cx = hero.x + hero.w / 2;
            for (int i = 0; i < ladders.Count; i++)
            {
                cladder ptrav = ladders[i];
                if (cx > ptrav.x + 8 && cx < ptrav.x + 37 && hero.y + hero.h > ptrav.y + margin && hero.y + hero.h <= ptrav.y + ptrav.h)
                {
                    return true;
                }
            }
            return false;
        }

        void checkfall()
        {
            if (hero.y > 620)
            {
                lives--;
                if (lives <= 0)
                {
                    state = 2;
                }
                else
                {
                    hero.x = lastx;
                    hero.y = lasty;
                    vy = 0;
                    invul = 60;
                    climbing = false;
                }
            }
        }

        void checkspikes()
        {
            bool hit = false;
            for (int i = 0; i < spikes.Count; i++)
            {
                cbox ptrav = spikes[i];
                if (hero.x + hero.w > ptrav.x && hero.x < ptrav.x + ptrav.w && hero.y + hero.h > ptrav.y && hero.y < ptrav.y + ptrav.h)
                {
                    hit = true;
                }
            }
            if (hit == true && invul == 0)
            {
                hurt();
            }
        }

        void hurt()
        {
            if (shield == true)
            {
                shield = false;
                invul = 60;
            }
            else
            {
                lives--;
                invul = 90;
                vy = -8;
                hero.x -= hero.dir * 30;
                if (hero.x < 0)
                {
                    hero.x = 0;
                }
                if (lives <= 0)
                {
                    state = 2;
                }
            }
        }

        void moveenemies()
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                cimageframe ptrav = enemies[i];
                moveenemy(ptrav, rand.Next(0, 100));
                if (ptrav.kind == 1 && level >= 2)
                {
                    flyerlaser(ptrav);
                }
                if (ptrav.kind == 4)
                {
                    frogshoot(ptrav);
                }
                if (ptrav.kind == 3)
                {
                    bossshoot(ptrav);
                }
                touchenemy(ptrav);
            }
        }

        void moveenemy(cimageframe ptrav, int r)
        {
            if (ptrav.kind == 0)
            {
                ptrav.x += ptrav.dir * 2;
                if (ptrav.x < ptrav.minx || ptrav.x + ptrav.w > ptrav.maxx)
                {
                    ptrav.dir = -ptrav.dir;
                }
            }
            if (ptrav.kind == 1 && ptrav.lasertime == 0)
            {
                ptrav.x += ptrav.dir * 3;
                ptrav.y += ptrav.diry * 2;
                if (ptrav.x < ptrav.minx || ptrav.x + ptrav.w > ptrav.maxx)
                {
                    ptrav.dir = -ptrav.dir;
                }
                if (ptrav.y < ptrav.miny || ptrav.y + ptrav.h > ptrav.maxy)
                {
                    ptrav.diry = -ptrav.diry;
                }
            }
            if (ptrav.kind == 2)
            {
                if (hero.x > ptrav.x - 320 && hero.x < ptrav.x + 320 && hero.y > ptrav.y - 100 && hero.y < ptrav.y + 100)
                {
                    if (hero.x > ptrav.x)
                    {
                        ptrav.x += 3;
                    }
                    else
                    {
                        ptrav.x -= 3;
                    }
                }
                else
                {
                    ptrav.x += ptrav.dir;
                    if (ptrav.x < ptrav.minx || ptrav.x + ptrav.w > ptrav.maxx)
                    {
                        ptrav.dir = -ptrav.dir;
                    }
                }
            }
            if (ptrav.kind == 3 && ptrav.lasertime == 0)
            {
                if (ptrav.hp * 2 <= ptrav.maxhp)
                {
                    ptrav.x += ptrav.dir * 6;
                }
                else
                {
                    ptrav.x += ptrav.dir * 4;
                }
                if (ptrav.x < ptrav.minx || ptrav.x + ptrav.w > ptrav.maxx)
                {
                    ptrav.dir = -ptrav.dir;
                }
                if (r == 0)
                {
                    ptrav.dir = -ptrav.dir;
                }
            }
            if (ptrav.x < ptrav.minx)
            {
                ptrav.x = ptrav.minx;
            }
            if (ptrav.x + ptrav.w > ptrav.maxx)
            {
                ptrav.x = ptrav.maxx - ptrav.w;
            }
        }

        void flyerlaser(cimageframe ptrav)
        {
            if (ptrav.lasertime > 0)
            {
                ptrav.lasertime--;
                if (ptrav.lasertime < 40)
                {
                    enemylaserhit(ptrav);
                }
            }
            else
            {
                ptrav.counter++;
                if (ptrav.counter >= 120)
                {
                    int cx = ptrav.x + ptrav.w / 2;
                    if (hero.x + hero.w > cx - 250 && hero.x < cx + 250)
                    {
                        ptrav.counter = 0;
                        ptrav.lasertime = 60;
                    }
                }
            }
        }

        void enemylaserhit(cimageframe ptrav)
        {
            int cx = ptrav.x + ptrav.w / 2;
            if (invul == 0 && hero.x + hero.w > cx - 6 && hero.x < cx + 6 && hero.y + hero.h > ptrav.y + ptrav.h)
            {
                hurt();
            }
        }

        void frogshoot(cimageframe ptrav)
        {
            ptrav.counter++;
            if (ptrav.counter >= 80)
            {
                ptrav.counter = 0;
                if (hero.x > ptrav.x - 450 && hero.x < ptrav.x + 450 && hero.y > ptrav.y - 150 && hero.y < ptrav.y + 150)
                {
                    addenemybullet(ptrav, 10, 8, 6, 0);
                }
            }
        }

        void bossshoot(cimageframe ptrav)
        {
            if (ptrav.hp * 2 <= ptrav.maxhp && rage == false)
            {
                rage = true;
                showmsg(6);
            }
            if (ptrav.lasertime > 0)
            {
                ptrav.lasertime--;
                if (ptrav.lasertime < 20)
                {
                    bosslaserhit(ptrav);
                }
            }
            else
            {
                bosssaws(ptrav);
                if (rage == true)
                {
                    startbosslaser(ptrav);
                }
            }
        }

        void bosssaws(cimageframe ptrav)
        {
            bosscounter++;
            if (rage == false && bosscounter >= 70)
            {
                bosscounter = 0;
                addenemybullet(ptrav, 40, 40, 7, 0);
            }
            if (rage == true && bosscounter >= 45)
            {
                bosscounter = 0;
                addenemybullet(ptrav, 40, 40, 8, -2);
                addenemybullet(ptrav, 40, 40, 8, 0);
                addenemybullet(ptrav, 40, 40, 8, 2);
            }
        }

        void startbosslaser(cimageframe ptrav)
        {
            ptrav.counter++;
            if (ptrav.counter >= 150)
            {
                ptrav.counter = 0;
                ptrav.lasertime = 45;
                if (hero.x > ptrav.x)
                {
                    ptrav.laserdir = 1;
                }
                else
                {
                    ptrav.laserdir = -1;
                }
            }
        }

        void bosslaserhit(cimageframe ptrav)
        {
            int ly = ptrav.y + 50;
            bool side = false;
            if (ptrav.laserdir == 1 && hero.x + hero.w > ptrav.x + ptrav.w)
            {
                side = true;
            }
            if (ptrav.laserdir == -1 && hero.x < ptrav.x)
            {
                side = true;
            }
            if (invul == 0 && side == true && hero.y + hero.h > ly - 6 && hero.y < ly + 6)
            {
                hurt();
            }
        }

        void touchenemy(cimageframe ptrav)
        {
            if (hero.x + hero.w > ptrav.x && hero.x < ptrav.x + ptrav.w && hero.y + hero.h > ptrav.y && hero.y < ptrav.y + ptrav.h)
            {
                if (vy > 0 && hero.y + hero.h - vy <= ptrav.y + 12)
                {
                    ptrav.hp -= 2;
                    vy = -10;
                    jumps = 1;
                }
                else
                {
                    if (invul == 0)
                    {
                        hurt();
                    }
                }
            }
        }

        void shoot()
        {
            if (cool == 0)
            {
                addbullet(hero.dir * 10, 0);
                cool = 12;
            }
        }

        void shoottriple()
        {
            if (cool == 0)
            {
                addbullet(hero.dir * 10, -3);
                addbullet(hero.dir * 10, 0);
                addbullet(hero.dir * 10, 3);
                cool = 25;
            }
        }

        void addbullet(int vx, int vy)
        {
            cimage pnn = new cimage();
            pnn.x = hero.x + hero.w / 2 - 9;
            pnn.y = hero.y + 18;
            pnn.vx = vx;
            pnn.vy = vy;
            pnn.img = fireimg;
            bullets.Add(pnn);
        }

        void addenemybullet(cimageframe ptrav, int dx, int dy, int speed, int vy)
        {
            cimage pnn = new cimage();
            pnn.img = sawimg;
            pnn.x = ptrav.x + dx;
            pnn.y = ptrav.y + dy;
            pnn.vy = vy;
            if (hero.x > ptrav.x)
            {
                pnn.vx = speed;
            }
            else
            {
                pnn.vx = -speed;
            }
            ebullets.Add(pnn);
        }

        void movebullets()
        {
            List<cimage> keep = new List<cimage>();
            for (int i = 0; i < bullets.Count; i++)
            {
                cimage ptrav = bullets[i];
                ptrav.x += ptrav.vx;
                ptrav.y += ptrav.vy;
                bool gone = false;
                if (ptrav.x < camx - 100 || ptrav.x > camx + 1060 || ptrav.y < -50 || ptrav.y > 600)
                {
                    gone = true;
                }
                for (int j = 0; j < walls.Count; j++)
                {
                    if (ptrav.x + 18 > walls[j].x && ptrav.x < walls[j].x + 45)
                    {
                        gone = true;
                    }
                }
                for (int j = 0; j < enemies.Count; j++)
                {
                    cimageframe pen = enemies[j];
                    if (gone == false && ptrav.x + 18 > pen.x && ptrav.x < pen.x + pen.w && ptrav.y + 18 > pen.y && ptrav.y < pen.y + pen.h)
                    {
                        pen.hp -= 1;
                        gone = true;
                    }
                }
                if (gone == false)
                {
                    keep.Add(ptrav);
                }
            }
            bullets = keep;
        }

        void moveenemybullets()
        {
            List<cimage> keep = new List<cimage>();
            for (int i = 0; i < ebullets.Count; i++)
            {
                cimage ptrav = ebullets[i];
                ptrav.x += ptrav.vx;
                ptrav.y += ptrav.vy;
                bool gone = false;
                if (ptrav.x < camx - 100 || ptrav.x > camx + 1060)
                {
                    gone = true;
                }
                if (invul == 0 && ptrav.x + 22 > hero.x && ptrav.x < hero.x + hero.w && ptrav.y + 22 > hero.y && ptrav.y < hero.y + hero.h)
                {
                    hurt();
                    gone = true;
                }
                if (gone == false)
                {
                    keep.Add(ptrav);
                }
            }
            ebullets = keep;
        }

        void uselaser()
        {
            laser = false;
            if (kc == true && energy >= 2)
            {
                laser = true;
                energy -= 2;
                lasercounter++;
                if (lasercounter >= 5)
                {
                    lasercounter = 0;
                    laserhit();
                }
            }
            else
            {
                if (energy < 200)
                {
                    energy++;
                }
            }
        }

        void laserhit()
        {
            int lx = camx;
            int lw = hero.x - camx;
            if (hero.dir == 1)
            {
                lx = hero.x + hero.w;
                lw = camx + 960 - lx;
            }
            for (int i = 0; i < enemies.Count; i++)
            {
                cimageframe ptrav = enemies[i];
                if (lx + lw > ptrav.x && lx < ptrav.x + ptrav.w && hero.y + 28 > ptrav.y && hero.y + 22 < ptrav.y + ptrav.h)
                {
                    ptrav.hp -= 1;
                }
            }
            List<cbox> keep = new List<cbox>();
            for (int i = 0; i < walls.Count; i++)
            {
                cbox ptrav = walls[i];
                if (lx + lw > ptrav.x && lx < ptrav.x + 45)
                {
                    ptrav.hp -= 1;
                }
                if (ptrav.hp <= 0)
                {
                    score += 30;
                }
                else
                {
                    keep.Add(ptrav);
                }
            }
            walls = keep;
        }

        void removedeadenemies()
        {
            List<cimageframe> keep = new List<cimageframe>();
            for (int i = 0; i < enemies.Count; i++)
            {
                cimageframe ptrav = enemies[i];
                if (ptrav.hp <= 0)
                {
                    if (ptrav.kind == 3)
                    {
                        score += 500;
                    }
                    else
                    {
                        score += 50;
                    }
                }
                else
                {
                    keep.Add(ptrav);
                }
            }
            enemies = keep;
        }

        void collectitems()
        {
            List<cimage> keep = new List<cimage>();
            for (int i = 0; i < items.Count; i++)
            {
                cimage ptrav = items[i];
                if (hero.x + hero.w > ptrav.x && hero.x < ptrav.x + 32 && hero.y + hero.h > ptrav.y && hero.y < ptrav.y + 32)
                {
                    takeitem(ptrav);
                }
                else
                {
                    keep.Add(ptrav);
                }
            }
            items = keep;
        }

        void takeitem(cimage ptrav)
        {
            if (ptrav.kind == 0)
            {
                score += 10;
            }
            if (ptrav.kind == 1)
            {
                if (lives < 5)
                {
                    lives++;
                }
                else
                {
                    score += 50;
                }
            }
            if (ptrav.kind == 2)
            {
                shards++;
                score += 100;
                if (shards == 3)
                {
                    showmsg(7);
                }
                else
                {
                    showmsg(8);
                }
            }
            if (ptrav.kind == 3)
            {
                shield = true;
            }
        }

        void checkboss()
        {
            bool bossalive = false;
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].kind == 3)
                {
                    bossalive = true;
                }
            }
            if (level == 3 && bossalive == false)
            {
                state = 1;
            }
        }

        bool checkflag()
        {
            if (level < 3 && hero.x + hero.w > flagx && hero.x < flagx + 45 && hero.y + hero.h > 386)
            {
                level++;
                setlevel();
                return true;
            }
            return false;
        }

        void movecamera()
        {
            camx = hero.x + hero.w / 2 - 480;
            if (camx < 0)
            {
                camx = 0;
            }
            if (camx > worldw - 960)
            {
                camx = worldw - 960;
            }
        }

        void savebest()
        {
            if (score > best)
            {
                best = score;
            }
        }

        void showmsg(int num)
        {
            msgnum = num;
            msgtime = 70;
        }

        void startgame()
        {
            state = 0;
            showmsg(1);
            msgtime = 80;
        }

        void restart()
        {
            lives = 3;
            score = 0;
            level = 1;
            shield = false;
            saved = false;
            setlevel();
        }

        void setimages()
        {
            bgimg = new Bitmap("bg.png");
            tgrass = new Bitmap("t_top.png");
            tdirt = new Bitmap("t_dirt.png");
            thl = new Bitmap("t_hl.png");
            thm = new Bitmap("t_hm.png");
            thr = new Bitmap("t_hr.png");
            tel = new Bitmap("t_el.png");
            tem = new Bitmap("t_em.png");
            ter = new Bitmap("t_er.png");
            ladtop = new Bitmap("lad_top.png");
            ladmid = new Bitmap("lad_mid.png");
            coinimg = new Bitmap("coin.png");
            heartimg = new Bitmap("heart.png");
            shardimg = new Bitmap("shard.png");
            shieldimg = new Bitmap("shield.png");
            fireimg = new Bitmap("fire.png");
            sawimg = new Bitmap("saw.png");
            springimg = new Bitmap("spring.png");
            spikesimg = new Bitmap("spikes.png");
            wallimg = new Bitmap("wall.png");
            gateimg = new Bitmap("gate.png");
            flag1 = new Bitmap("flag1.png");
            flag2 = new Bitmap("flag2.png");
            flagicon = new Bitmap("flagicon.png");
            s1 = new Bitmap("s1.png");
            s2 = new Bitmap("s2.png");
            f1 = new Bitmap("f1.png");
            f2 = new Bitmap("f2.png");
            l1 = new Bitmap("l1.png");
            l2 = new Bitmap("l2.png");
            fr1 = new Bitmap("fr1.png");
            fr2 = new Bitmap("fr2.png");
            b1 = new Bitmap("b1.png");
            b2 = new Bitmap("b2.png");
        }

        void sethero()
        {
            for (int i = 1; i <= 6; i++)
            {
                Bitmap img = new Bitmap("pr" + i.ToString() + ".png");
                hero.limgs.Add(img);
            }
            for (int i = 1; i <= 6; i++)
            {
                Bitmap img = new Bitmap("pl" + i.ToString() + ".png");
                hero.limgs.Add(img);
            }
            hero.w = 32;
            hero.h = 53;
            hero.ox = -19;
            hero.oy = -17;
        }

        void setgate()
        {
            gate.y = 0;
            gate.n = 10;
            gate.img = gateimg;
        }

        void setlevel()
        {
            tiles = new List<tile>();
            ladders = new List<cladder>();
            items = new List<cimage>();
            enemies = new List<cimageframe>();
            bullets = new List<cimage>();
            ebullets = new List<cimage>();
            springs = new List<cbox>();
            spikes = new List<cbox>();
            walls = new List<cbox>();
            state = 0;
            shards = 0;
            gate.x = -1000;
            rage = false;
            bosscounter = 0;
            lasercounter = 0;
            energy = 200;
            cool = 0;
            invul = 0;
            camx = 0;
            hero.x = 100;
            hero.y = 390;
            vy = 0;
            jumps = 0;
            hero.dir = 1;
            lastx = 100;
            lasty = 390;
            climbing = false;
            laser = false;
            kleft = false;
            kright = false;
            kup = false;
            kdown = false;
            kc = false;
            kspace = false;
            mleft = false;
            if (level == 1)
            {
                setlevel1();
                showmsg(1);
            }
            if (level == 2)
            {
                setlevel2();
                showmsg(2);
            }
            if (level == 3)
            {
                setlevel3();
                showmsg(3);
            }
            msgtime = 80;
        }

        void setlevel1()
        {
            worldw = 70 * 45;
            flagx = 66 * 45;
            gate.x = 64 * 45;

            addground(0, 20);
            addground(23, 22);
            addground(48, 22);
            addshelf(6, 8, 3);
            addshelf(11, 6, 3);
            addshelf(15, 5, 6);
            addshelf(30, 4, 6);
            addshelf(39, 3, 4);
            addshelf(55, 2, 3);

            addladder(16, 5, 5);
            addladder(56, 2, 8);
            addlift(28, 4, 10, 2);
            addspring(40);
            addspike(35);
            addspike(60);
            addwall(51);

            addcoins(3, 9, 5);
            addcoins(6, 7, 3);
            addcoins(11, 5, 3);
            addcoins(16, 4, 4);
            addcoins(25, 9, 3);
            addcoins(31, 3, 4);
            addcoins(39, 2, 4);
            addcoins(52, 9, 4);
            addcoins(58, 9, 3);
            addheart(34, 3);
            addheart(41, 2);
            addshard(20, 4);
            addshard(35, 3);
            addshard(57, 1);
            addshield(26, 9);

            addenemy(0, 10 * 45, 450, 8 * 45, 18 * 45, 0, 0);
            addenemy(0, 18 * 45, 225, 17 * 45, 21 * 45, 0, 0);
            addenemy(1, 33 * 45, 0, 31 * 45, 43 * 45, 250, 350);
            addenemy(0, 36 * 45, 450, 32 * 45, 44 * 45, 0, 0);
            addenemy(2, 55 * 45, 450, 52 * 45, 62 * 45, 0, 0);
            addenemy(0, 60 * 45, 450, 56 * 45, 63 * 45, 0, 0);
        }

        void setlevel2()
        {
            worldw = 120 * 45;
            flagx = 116 * 45;
            gate.x = 114 * 45;

            addground(0, 25);
            addground(28, 20);
            addground(52, 28);
            addground(83, 37);
            addshelf(8, 8, 3);
            addshelf(13, 6, 3);
            addshelf(18, 5, 7);
            addshelf(38, 4, 10);
            addshelf(57, 7, 5);
            addshelf(64, 5, 4);
            addshelf(69, 3, 5);
            addshelf(86, 2, 3);
            addshelf(95, 7, 4);
            addshelf(103, 5, 5);

            addladder(19, 5, 5);
            addladder(60, 7, 3);
            addladder(87, 2, 8);
            addlift(36, 4, 10, 2);
            addhlift(48, 8, 2, 48, 52);
            addhlift(80, 9, 2, 80, 83);
            addspring(70);
            addspike(33);
            addspike(54);
            addspike(77);
            addspike(89);
            addspike(99);
            addwall(65);

            addcoins(3, 9, 5);
            addcoins(8, 7, 3);
            addcoins(13, 5, 3);
            addcoins(19, 4, 5);
            addcoins(30, 9, 3);
            addcoins(39, 3, 8);
            addcoins(49, 7, 2);
            addcoins(58, 6, 4);
            addcoins(65, 4, 3);
            addcoins(69, 2, 5);
            addcoins(80, 8, 2);
            addcoins(86, 9, 4);
            addcoins(96, 6, 3);
            addcoins(104, 4, 5);
            addheart(46, 3);
            addheart(72, 2);
            addheart(106, 4);
            addshard(47, 3);
            addshard(82, 8);
            addshard(88, 1);
            addshield(71, 9);

            addenemy(0, 12 * 45, 450, 9 * 45, 23 * 45, 0, 0);
            addenemy(0, 21 * 45, 225, 20 * 45, 25 * 45, 0, 0);
            addenemy(1, 31 * 45, 0, 30 * 45, 42 * 45, 250, 350);
            addenemy(2, 44 * 45, 450, 40 * 45, 47 * 45, 0, 0);
            addenemy(1, 55 * 45, 0, 53 * 45, 63 * 45, 240, 340);
            addenemy(0, 58 * 45, 315, 57 * 45, 62 * 45, 0, 0);
            addenemy(2, 74 * 45, 450, 66 * 45, 79 * 45, 0, 0);
            addenemy(1, 67 * 45, 0, 64 * 45, 78 * 45, 100, 200);
            addenemy(2, 88 * 45, 450, 84 * 45, 94 * 45, 0, 0);
            addenemy(0, 96 * 45, 450, 92 * 45, 101 * 45, 0, 0);
            addenemy(1, 98 * 45, 0, 96 * 45, 106 * 45, 200, 300);
            addenemy(2, 108 * 45, 450, 102 * 45, 114 * 45, 0, 0);
            addenemy(4, 46 * 45, 450, 0, 0, 0, 0);
            addenemy(4, 62 * 45, 450, 0, 0, 0, 0);
            addenemy(4, 97 * 45, 315, 0, 0, 0, 0);
            addenemy(4, 100 * 45, 450, 0, 0, 0, 0);
        }

        void setlevel3()
        {
            worldw = 50 * 45;
            flagx = -1000;

            addground(0, 50);
            addshelf(5, 7, 4);
            addshelf(12, 5, 4);
            addshelf(20, 7, 4);
            addshelf(27, 5, 4);
            addshelf(34, 7, 4);
            addshelf(41, 5, 5);

            addladder(42, 5, 5);
            addspring(16);
            addspring(31);

            addcoins(5, 6, 4);
            addcoins(12, 4, 4);
            addcoins(20, 6, 4);
            addcoins(27, 4, 4);
            addcoins(34, 6, 4);
            addcoins(41, 4, 5);
            addheart(7, 6);
            addheart(29, 4);
            addheart(44, 4);
            addshield(24, 9);

            addenemy(2, 8 * 45, 450, 2 * 45, 18 * 45, 0, 0);
            addenemy(2, 44 * 45, 450, 38 * 45, 49 * 45, 0, 0);
            addenemy(4, 13 * 45, 225, 0, 0, 0, 0);
            addenemy(4, 35 * 45, 315, 0, 0, 0, 0);
            addenemy(4, 29 * 45, 225, 0, 0, 0, 0);
            addenemy(1, 20 * 45, 0, 10 * 45, 40 * 45, 150, 300);
            addenemy(3, 30 * 45, 450, 10 * 45, 48 * 45, 0, 0);
        }

        void addground(int col, int n)
        {
            tile pnn = new tile();
            pnn.kind = 0;
            pnn.x = col * 45;
            pnn.y = 450;
            pnn.w = n * 45;
            pnn.a = tgrass;
            pnn.b = tdirt;
            tiles.Add(pnn);
        }

        void addshelf(int col, int row, int n)
        {
            tile pnn = new tile();
            pnn.kind = 1;
            pnn.x = col * 45;
            pnn.y = row * 45;
            pnn.w = n * 45;
            pnn.a = thl;
            pnn.b = thm;
            pnn.c = thr;
            tiles.Add(pnn);
        }

        void addlift(int col, int rowtop, int rowbottom, int n)
        {
            tile pnn = new tile();
            pnn.kind = 2;
            pnn.x = col * 45;
            pnn.w = n * 45;
            pnn.miny = rowtop * 45;
            pnn.maxy = rowbottom * 45;
            pnn.y = pnn.maxy;
            pnn.dy = -2;
            pnn.a = tel;
            pnn.b = tem;
            pnn.c = ter;
            tiles.Add(pnn);
        }

        void addhlift(int col, int row, int n, int mincol, int maxcol)
        {
            tile pnn = new tile();
            pnn.kind = 2;
            pnn.x = col * 45;
            pnn.y = row * 45;
            pnn.w = n * 45;
            pnn.minx = mincol * 45;
            pnn.maxx = maxcol * 45;
            pnn.dx = 2;
            pnn.a = tel;
            pnn.b = tem;
            pnn.c = ter;
            tiles.Add(pnn);
        }

        void addladder(int col, int row, int n)
        {
            cladder pnn = new cladder();
            pnn.x = col * 45;
            pnn.y = row * 45;
            pnn.h = n * 45;
            pnn.top = ladtop;
            pnn.mid = ladmid;
            ladders.Add(pnn);
        }

        void additem(int kind, int col, int row, Bitmap img)
        {
            cimage pnn = new cimage();
            pnn.kind = kind;
            pnn.x = col * 45 + 6;
            pnn.y = row * 45 + 6;
            pnn.img = img;
            items.Add(pnn);
        }

        void addcoins(int col, int row, int n)
        {
            for (int i = 0; i < n; i++)
            {
                additem(0, col + i, row, coinimg);
            }
        }

        void addheart(int col, int row)
        {
            additem(1, col, row, heartimg);
        }

        void addshard(int col, int row)
        {
            additem(2, col, row, shardimg);
        }

        void addshield(int col, int row)
        {
            additem(3, col, row, shieldimg);
        }

        void addspring(int col)
        {
            cbox pnn = new cbox();
            pnn.x = col * 45;
            pnn.y = 420;
            pnn.w = 45;
            pnn.h = 30;
            pnn.oy = -15;
            pnn.n = 1;
            pnn.img = springimg;
            springs.Add(pnn);
        }

        void addspike(int col)
        {
            cbox pnn = new cbox();
            pnn.x = col * 45 + 8;
            pnn.y = 426;
            pnn.w = 29;
            pnn.h = 24;
            pnn.ox = -8;
            pnn.oy = -21;
            pnn.n = 1;
            pnn.img = spikesimg;
            spikes.Add(pnn);
        }

        void addwall(int col)
        {
            cbox pnn = new cbox();
            pnn.x = col * 45;
            pnn.y = 0;
            pnn.w = 45;
            pnn.h = 450;
            pnn.hp = 8;
            pnn.n = 10;
            pnn.img = wallimg;
            walls.Add(pnn);
        }

        void addenemy(int kind, int x, int bottom, int minx, int maxx, int miny, int maxy)
        {
            cimageframe pnn = new cimageframe();
            pnn.kind = kind;
            pnn.x = x;
            pnn.minx = minx;
            pnn.maxx = maxx;
            pnn.miny = miny;
            pnn.maxy = maxy;
            pnn.dir = 1;
            pnn.diry = 1;
            if (kind == 0)
            {
                pnn.w = 38;
                pnn.h = 30;
                pnn.hp = 2;
                pnn.ox = -3;
                pnn.oy = -15;
                pnn.limgs.Add(s1);
                pnn.limgs.Add(s2);
                pnn.y = bottom - pnn.h;
            }
            if (kind == 1)
            {
                pnn.w = 32;
                pnn.h = 38;
                pnn.hp = 2;
                pnn.ox = -2;
                pnn.oy = -2;
                pnn.limgs.Add(f1);
                pnn.limgs.Add(f2);
                pnn.y = (miny + maxy) / 2;
            }
            if (kind == 2)
            {
                pnn.w = 44;
                pnn.h = 36;
                pnn.hp = 3;
                pnn.ox = -3;
                pnn.oy = -14;
                pnn.limgs.Add(l1);
                pnn.limgs.Add(l2);
                pnn.y = bottom - pnn.h;
            }
            if (kind == 3)
            {
                pnn.w = 95;
                pnn.h = 88;
                pnn.hp = 60;
                pnn.ox = -7;
                pnn.oy = -22;
                pnn.limgs.Add(b1);
                pnn.limgs.Add(b2);
                pnn.y = bottom - pnn.h;
            }
            if (kind == 4)
            {
                pnn.minx = 0;
                pnn.maxx = 6000;
                pnn.w = 40;
                pnn.h = 38;
                pnn.hp = 3;
                pnn.ox = -3;
                pnn.oy = -7;
                pnn.limgs.Add(fr1);
                pnn.limgs.Add(fr2);
                pnn.counter = rand.Next(0, 80);
                pnn.y = bottom - pnn.h;
            }
            pnn.maxhp = pnn.hp;
            enemies.Add(pnn);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            off_image = new Bitmap(960, 540);
            source.Width = 960;
            source.Height = 540;
            setimages();
            sethero();
            setgate();
            restart();
            state = 3;
            msgtime = 0;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawDBuffer(e.Graphics);
        }

        void DrawDBuffer(Graphics g)
        {
            Graphics g2 = Graphics.FromImage(off_image);
            Drawscene(g2);
            dest.Width = this.ClientSize.Width;
            dest.Height = this.ClientSize.Height;
            g.DrawImage(off_image, dest, source, GraphicsUnit.Pixel);
        }

        void Drawscene(Graphics g)
        {
            drawbackground(g);
            drawworld(g);
            drawenemies(g);
            drawbullets(g);
            drawlaser(g);
            drawhero(g);
            if (state == 3)
            {
                drawintro(g);
            }
            else
            {
                drawhud(g);
                drawmessage(g);
            }
            if (state == 1)
            {
                drawwin(g);
            }
            if (state == 2)
            {
                drawlose(g);
            }
            if (state == 4)
            {
                drawpause(g);
            }
        }

        void drawbackground(Graphics g)
        {
            g.Clear(Color.FromArgb(150, 200, 240));
            int start = -(camx / 3 % 480);
            for (int x = start; x < 960; x += 480)
            {
                g.DrawImage(bgimg, x, 0);
            }
        }

        void drawworld(Graphics g)
        {
            for (int i = 0; i < tiles.Count; i++)
            {
                tile ptrav = tiles[i];
                ptrav.drawmytile(g, camx);
            }
            for (int i = 0; i < ladders.Count; i++)
            {
                cladder ptrav = ladders[i];
                ptrav.drawmyimage(g, camx);
            }
            for (int i = 0; i < walls.Count; i++)
            {
                cbox ptrav = walls[i];
                ptrav.drawmyimage(g, camx);
            }
            if (shards < 3)
            {
                gate.drawmyimage(g, camx);
            }
            for (int i = 0; i < springs.Count; i++)
            {
                cbox ptrav = springs[i];
                ptrav.drawmyimage(g, camx);
            }
            for (int i = 0; i < spikes.Count; i++)
            {
                cbox ptrav = spikes[i];
                ptrav.drawmyimage(g, camx);
            }
            for (int i = 0; i < items.Count; i++)
            {
                cimage ptrav = items[i];
                ptrav.drawmyimage(g, camx);
            }
            if (level < 3)
            {
                Bitmap flag = flag1;
                if (flagframe == 1)
                {
                    flag = flag2;
                }
                g.DrawImage(flag, flagx - camx, 386);
            }
        }

        void drawenemies(Graphics g)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                cimageframe ptrav = enemies[i];
                if (ptrav.kind == 1 && ptrav.lasertime > 0)
                {
                    drawenemylaser(g, ptrav);
                }
                if (ptrav.kind == 3 && ptrav.lasertime > 0)
                {
                    drawbosslaser(g, ptrav);
                }
                ptrav.ind_img = enemyframe;
                ptrav.drawmyimage(g, camx);
                if (ptrav.kind == 3)
                {
                    g.FillRectangle(Brushes.Black, ptrav.x - camx, ptrav.y - 22, 104, 14);
                    g.FillRectangle(Brushes.Red, ptrav.x - camx + 2, ptrav.y - 20, ptrav.hp * 100 / ptrav.maxhp, 10);
                }
            }
        }

        void drawenemylaser(Graphics g, cimageframe ptrav)
        {
            int cx = ptrav.x + ptrav.w / 2 - camx;
            int ly = ptrav.y + ptrav.h;
            if (ptrav.lasertime >= 40)
            {
                if (blink == true)
                {
                    g.DrawLine(new Pen(Color.Magenta, 2), cx, ly, cx, 450);
                }
            }
            else
            {
                g.DrawLine(new Pen(Color.Magenta, 10), cx, ly, cx, 450);
                g.DrawLine(new Pen(Color.White, 4), cx, ly, cx, 450);
            }
        }

        void drawbosslaser(Graphics g, cimageframe ptrav)
        {
            int ly = ptrav.y + 50;
            int x1 = ptrav.x + ptrav.w - camx;
            int x2 = 960;
            if (ptrav.laserdir == -1)
            {
                x1 = ptrav.x - camx;
                x2 = 0;
            }
            if (ptrav.lasertime >= 20)
            {
                if (blink == true)
                {
                    g.DrawLine(new Pen(Color.Orange, 2), x1, ly, x2, ly);
                }
            }
            else
            {
                g.DrawLine(new Pen(Color.OrangeRed, 12), x1, ly, x2, ly);
                g.DrawLine(new Pen(Color.Yellow, 4), x1, ly, x2, ly);
            }
        }

        void drawbullets(Graphics g)
        {
            for (int i = 0; i < bullets.Count; i++)
            {
                cimage ptrav = bullets[i];
                ptrav.drawmyimage(g, camx);
            }
            for (int i = 0; i < ebullets.Count; i++)
            {
                cimage ptrav = ebullets[i];
                ptrav.drawmyimage(g, camx);
            }
        }

        void drawlaser(Graphics g)
        {
            if (laser == true)
            {
                int ly = hero.y + 25;
                int x1 = hero.x + hero.w - camx;
                int x2 = 960;
                if (hero.dir == -1)
                {
                    x1 = hero.x - camx;
                    x2 = 0;
                }
                g.DrawLine(new Pen(Color.Red, 8), x1, ly, x2, ly);
                g.DrawLine(new Pen(Color.White, 3), x1, ly, x2, ly);
            }
        }

        void drawhero(Graphics g)
        {
            if (shield == true)
            {
                g.DrawEllipse(new Pen(Color.Cyan, 3), hero.x - camx - 14, hero.y - 8, 60, 66);
            }
            int frame = 0;
            if (kleft == true || kright == true)
            {
                frame = 1 + walkframe;
            }
            if (grounded == false)
            {
                frame = 3;
            }
            if (climbing == true)
            {
                frame = 4 + climbframe;
            }
            if (hero.dir == -1)
            {
                frame = frame + 6;
            }
            hero.ind_img = frame;
            if (invul == 0 || blink == false)
            {
                hero.drawmyimage(g, camx);
            }
        }

        void drawhud(Graphics g)
        {
            g.FillRectangle(Brushes.Black, 6, 6, 520, 30);
            if (level < 3)
            {
                g.DrawString("level " + level.ToString() + "    score: " + score.ToString() + "    best: " + best.ToString() + "    shards: " + shards.ToString() + " / 3", fhud, Brushes.White, 12, 10);
            }
            else
            {
                g.DrawString("level " + level.ToString() + "    score: " + score.ToString() + "    best: " + best.ToString(), fhud, Brushes.White, 12, 10);
            }
            for (int i = 0; i < lives; i++)
            {
                g.DrawImage(heartimg, 10 + i * 36, 48);
            }
            g.FillRectangle(Brushes.Black, 740, 10, 208, 20);
            g.FillRectangle(Brushes.Yellow, 744, 14, energy, 12);
            if (level < 3)
            {
                g.FillRectangle(Brushes.Black, 330, 516, 300, 14);
                g.FillRectangle(Brushes.LimeGreen, 332, 518, (hero.x + hero.w) * 296 / worldw, 10);
                g.DrawImage(flagicon, 626, 500);
            }
        }

        void drawmessage(Graphics g)
        {
            if (msgtime > 0 && state == 0)
            {
                drawmsgbox(g);
            }
        }

        void drawmsgbox(Graphics g)
        {
            if (msgnum == 1)
            {
                g.FillRectangle(Brushes.Black, 411, 200, 138, 54);
                g.DrawString("level 1", fmsg, Brushes.Yellow, 431, 208);
            }
            if (msgnum == 2)
            {
                g.FillRectangle(Brushes.Black, 411, 200, 138, 54);
                g.DrawString("level 2", fmsg, Brushes.Yellow, 431, 208);
            }
            if (msgnum == 3)
            {
                g.FillRectangle(Brushes.Black, 390, 200, 180, 54);
                g.DrawString("boss level", fmsg, Brushes.Yellow, 410, 208);
            }
            if (msgnum == 4)
            {
                g.FillRectangle(Brushes.Black, 243, 200, 474, 54);
                g.DrawString("cracked wall! use the laser (C)", fmsg, Brushes.Yellow, 263, 208);
            }
            if (msgnum == 5)
            {
                g.FillRectangle(Brushes.Black, 173, 200, 614, 54);
                g.DrawString("the gate is locked: find 3 crystal shards", fmsg, Brushes.Yellow, 193, 208);
            }
            if (msgnum == 6)
            {
                g.FillRectangle(Brushes.Black, 313, 200, 334, 54);
                g.DrawString("the warlord is angry!", fmsg, Brushes.Yellow, 333, 208);
            }
            if (msgnum == 7)
            {
                g.FillRectangle(Brushes.Black, 341, 200, 278, 54);
                g.DrawString("the gate is open!", fmsg, Brushes.Yellow, 361, 208);
            }
            if (msgnum == 8)
            {
                g.FillRectangle(Brushes.Black, 327, 200, 306, 54);
                g.DrawString("crystal shard " + shards.ToString() + " / 3", fmsg, Brushes.Yellow, 347, 208);
            }
        }

        void drawpanel(Graphics g)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(20, 25, 40)), 0, 0, 960, 540);
        }

        void drawintro(Graphics g)
        {
            drawpanel(g);
            g.DrawString("CRYSTAL QUEST", ftitle, Brushes.Yellow, 246, 50);
            g.DrawString("The Warlord shattered the village crystal and stole it.", ftext, Brushes.White, 205, 150);
            g.DrawString("Collect 3 crystal shards in each level to open the gate.", ftext, Brushes.White, 200, 185);
            g.DrawString("Use ladders and elevators to reach the high shards.", ftext, Brushes.White, 225, 220);
            g.DrawString("Cracked walls only break with the laser. Then beat the Warlord.", ftext, Brushes.White, 165, 255);
            g.DrawString("Level 2: flyers fire a laser down. The angry Warlord fires one too: jump!", ftext, Brushes.White, 115, 290);
            g.DrawString("Arrows: move, jump, climb     Hold Space / Left click: shoot", ftext, Brushes.White, 180, 340);
            g.DrawString("X / Right click: triple shot     C: laser     P: pause", ftext, Brushes.White, 210, 375);
            g.DrawString("Best score: " + best.ToString(), ftext, Brushes.Yellow, 415, 420);
            g.DrawString("Press Enter or click to start", ftext, Brushes.White, 335, 460);
        }

        void drawwin(Graphics g)
        {
            drawpanel(g);
            g.DrawString("YOU WIN!", ftitle, Brushes.Yellow, 336, 50);
            g.DrawString("You defeated the Warlord and saved the crystal.", ftext, Brushes.White, 245, 170);
            g.DrawString("Score: " + score.ToString() + "     Best: " + best.ToString(), ftext, Brushes.White, 350, 210);
            g.DrawString("Press Enter to play again", ftext, Brushes.White, 355, 290);
        }

        void drawlose(Graphics g)
        {
            drawpanel(g);
            g.DrawString("GAME OVER", ftitle, Brushes.Yellow, 318, 50);
            g.DrawString("The Warlord keeps the crystal.", ftext, Brushes.White, 330, 170);
            g.DrawString("Score: " + score.ToString() + "     Best: " + best.ToString(), ftext, Brushes.White, 350, 210);
            g.DrawString("Press Enter to try again", ftext, Brushes.White, 360, 290);
        }

        void drawpause(Graphics g)
        {
            drawpanel(g);
            g.DrawString("PAUSED", ftitle, Brushes.Yellow, 372, 50);
            g.DrawString("Shards: " + shards.ToString() + " / 3     Lives: " + lives.ToString(), ftext, Brushes.White, 350, 170);
            g.DrawString("Press P to continue", ftext, Brushes.White, 385, 250);
        }
    }
}
